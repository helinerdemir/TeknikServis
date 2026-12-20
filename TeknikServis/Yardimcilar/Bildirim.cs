using System;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace TeknikServis.Yardimcilar
{
    /// <summary>
    /// Mail ve SMS gönderimi. Her gönderim (başarılı/başarısız) TBLBILDIRIM tablosuna kaydedilir.
    /// Mail: Gmail SMTP (smtp.gmail.com:587, SSL). Şifre kaynak kodda değil, Ayarlar (DPAPI) içinde saklanır.
    /// SMS: ücretli operatör API'si gerektirdiği için simülasyon modunda çalışır (mesaj doğrulanır ve kaydedilir).
    /// </summary>
    public static class Bildirim
    {
        public const string MailAdresi = "MailAdresi";
        public const string MailSifre = "MailUygulamaSifresi";
        public const string WebAdresi = "http://localhost:44380/Sorgula.aspx";

        public static bool MailAyarliMi => !string.IsNullOrEmpty(Ayarlar.Getir(MailAdresi)) && !string.IsNullOrEmpty(Ayarlar.Getir(MailSifre));

        public static bool MailGecerli(string mail) =>
            !string.IsNullOrWhiteSpace(mail) && Regex.IsMatch(mail.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        /// <summary>Türkiye cep telefonu: 05xx xxx xx xx (boşluk, tire, +90 kabul edilir). Geçerliyse 05xxxxxxxxx döner.</summary>
        public static string TelefonDuzelt(string tel)
        {
            if (string.IsNullOrWhiteSpace(tel)) return null;
            string r = new string(tel.Where(char.IsDigit).ToArray());
            if (r.StartsWith("90") && r.Length == 12) r = r.Substring(2);
            if (r.Length == 10 && r.StartsWith("5")) r = "0" + r;
            return r.Length == 11 && r.StartsWith("05") ? r : null;
        }

        public static void MailGonder(string alici, string konu, string icerik)
        {
            string gonderen = Ayarlar.Getir(MailAdresi), sifre = Ayarlar.Getir(MailSifre);
            try
            {
                if (string.IsNullOrEmpty(gonderen) || string.IsNullOrEmpty(sifre))
                    throw new InvalidOperationException("Mail ayarları yapılmamış. Gönderen Gmail adresini ve uygulama şifresini girip kaydedin.");
                if (!MailGecerli(alici)) throw new ArgumentException("Alıcı mail adresi geçersiz: " + alici);
                using (var mesaj = new MailMessage(new MailAddress(gonderen, "Teknik Servis"), new MailAddress(alici.Trim())))
                using (var smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    mesaj.Subject = konu;
                    mesaj.Body = icerik;
                    mesaj.BodyEncoding = mesaj.SubjectEncoding = System.Text.Encoding.UTF8;
                    smtp.EnableSsl = true;
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential(gonderen, sifre.Replace(" ", ""));
                    smtp.Timeout = 20000;
                    ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                    smtp.Send(mesaj);
                }
                Kaydet("Mail", alici, konu, icerik, true, null);
            }
            catch (Exception ex)
            {
                Kaydet("Mail", alici, konu, icerik, false, ex.Message);
                throw;
            }
        }

        /// <summary>SMS simülasyonu: numara ve uzunluk doğrulanır, gönderim kaydedilir. Gerçek operatöre bağlanmak için sadece bu metot değişir.</summary>
        public static void SmsGonder(string telefon, string mesaj)
        {
            string tel = TelefonDuzelt(telefon);
            try
            {
                if (tel == null) throw new ArgumentException("Geçersiz cep telefonu numarası: " + telefon);
                if (string.IsNullOrWhiteSpace(mesaj)) throw new ArgumentException("Mesaj boş olamaz.");
                if (mesaj.Length > 459) throw new ArgumentException("Mesaj en fazla 3 SMS (459 karakter) olabilir.");
                Kaydet("SMS", tel, "SMS (" + SmsAdedi(mesaj) + " adet, simülasyon)", mesaj, true, null);
            }
            catch (Exception ex)
            {
                Kaydet("SMS", telefon, "SMS", mesaj, false, ex.Message);
                throw;
            }
        }

        /// <summary>Türkçe karakter içeren SMS 70, içermeyen 160 karakterde bir bölünür (153/67 birleşik).</summary>
        public static int SmsAdedi(string mesaj)
        {
            if (string.IsNullOrEmpty(mesaj)) return 0;
            bool unicode = mesaj.Any(c => "çğıöşüÇĞİÖŞÜ".IndexOf(c) >= 0 || c > 127);
            int tek = unicode ? 70 : 160, coklu = unicode ? 67 : 153;
            return mesaj.Length <= tek ? 1 : (int)Math.Ceiling(mesaj.Length / (double)coklu);
        }

        public static void Kaydet(string tur, string alici, string konu, string icerik, bool basarili, string hata)
        {
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLBILDIRIM.Add(new TBLBILDIRIM
                    {
                        TUR = tur, ALICI = Kes(alici, 100), KONU = Kes(konu, 150), ICERIK = Kes(icerik, 2000),
                        TARIH = DateTime.Now, BASARILI = basarili, HATA = Kes(hata, 500)
                    });
                    db.SaveChanges();
                }
            }
            catch { /* kayıt hatası gönderimi engellemesin */ }
        }

        private static string Kes(string s, int n) => s == null ? null : (s.Length > n ? s.Substring(0, n) : s);

        // ------------------------------------------------------------------ hazır mesaj şablonları
        public static string[] Sablonlar = { "Serbest mesaj", "Servis durumu bilgisi", "Cihazınız teslime hazır", "Parça bekleniyor", "Fiyat onayı" };

        /// <summary>Seçilen servis kaydına göre konu ve mesaj metni üretir.</summary>
        public static void SablonUret(string sablon, int? islemId, bool kisa, out string konu, out string metin)
        {
            konu = ""; metin = "";
            if (sablon == Sablonlar[0] || islemId == null) return;
            using (var db = new DbTeknikServisEntities())
            {
                var k = db.TBLURUNKABUL.Find(islemId.Value);
                if (k == null) return;
                string musteri = k.TBLCARI == null ? "Değerli müşterimiz" : k.TBLCARI.AD + " " + k.TBLCARI.SOYAD;
                string urun = k.TBLURUN == null ? "cihazınız" : k.TBLURUN.MARKA + " " + k.TBLURUN.AD;
                string no = "TS-" + k.ISLEMID.ToString("0000");
                var son = db.TBLARIZADETAY.Where(a => a.ISLEMID == k.ISLEMID).OrderByDescending(a => a.ARIZAID).FirstOrDefault();
                decimal? ucret = son?.NETFIYAT ?? son?.ONFIYAT;
                string durumCumle;
                if (sablon == Sablonlar[2]) durumCumle = "onarımı tamamlanmış olup teslim almaya hazırdır.";
                else if (sablon == Sablonlar[3]) durumCumle = "için gerekli parça sipariş edilmiştir; parça gelince onarıma devam edilecektir.";
                else if (sablon == Sablonlar[4]) durumCumle = "için tahmini onarım ücreti " + (ucret?.ToString("c2") ?? "belirlenecek") + " olarak hesaplanmıştır. Onayınızı bekliyoruz.";
                else durumCumle = "güncel durumu: " + (k.DURUM ?? "-") + ".";
                konu = "Servis Bilgilendirme - " + no;
                if (kisa)
                    metin = "Sayın " + musteri + ", " + no + " numaralı " + urun + " " + durumCumle + " Seri no ile sorgulama: " + k.SERINO + " - Teknik Servis";
                else
                    metin = "Sayın " + musteri + ",\n\n" + no + " numaralı servis kaydındaki " + urun + " (Seri No: " + k.SERINO + ") " + durumCumle
                          + "\n\nCihazınızın durumunu web sitemizden seri numarası ile sorgulayabilirsiniz:\n" + WebAdresi
                          + "\n\nGeliş tarihi: " + (k.GELISTARIH?.ToString("dd.MM.yyyy") ?? "-")
                          + (ucret != null ? "\nTahmini ücret: " + ucret.Value.ToString("c2") : "")
                          + "\n\nSaygılarımızla,\nTeknik Servis";
            }
        }
    }
}
