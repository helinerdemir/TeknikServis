using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TeknikServis.Yardimcilar
{
    /// <summary>
    /// Projenin kendi yapay zekâ modeli (internet / dış servis kullanmaz):
    ///  1) Naive Bayes sınıflandırıcı: şikâyet metnindeki kelimelerden arıza nedenini olasılıkla tahmin eder.
    ///  2) TF-IDF + kosinüs benzerliği: veritabanındaki en benzer geçmiş arızaları bulur.
    ///  3) Arıza bilgi bankası: tahmin edilen neden için çözüm adımı, parça, süre, maliyet ve güvenlik bilgisi verir.
    /// Model her analizde bilgi bankası + veritabanındaki servis kayıtlarıyla yeniden eğitilir (milisaniyeler sürer).
    /// </summary>
    public class YerelAi
    {
        public const string ModelAdi = "Yerel Model (Naive Bayes + TF-IDF)";
        private static readonly CultureInfo Tr = new CultureInfo("tr-TR");
        private static readonly HashSet<string> Durak = new HashSet<string>
        { "ve", "ile", "ama", "çok", "bir", "bu", "şu", "da", "de", "ki", "mi", "gibi", "için", "sonra", "bazı", "daha", "olarak", "en", "her", "hem", "ise", "cihaz", "ürün" };
        private static readonly string[] TehlikeKelimeleri = { "duman", "yanık", "koku", "kıvılcım", "şişmiş", "şişme", "patla", "elektrik çarp", "kaçak", "alev" };

        // ------------------------------------------------------------------ veri yapıları
        public class Kayit
        {
            public int ISLEMID { get; set; }
            public string URUN { get; set; }
            public string MARKA { get; set; }
            public string KATEGORI { get; set; }
            public string ARIZA { get; set; }
            public string SORUN { get; set; }
            public string ISLEMLER { get; set; }
            public decimal? UCRET { get; set; }
            public string DURUM { get; set; }
            public double? SURE_GUN { get; set; }
        }

        public class Benzer
        {
            public int ISLEMID { get; set; }
            public string URUN { get; set; }
            public string MARKA { get; set; }
            public string ARIZA { get; set; }
            public string SORUN { get; set; }
            public string ISLEMLER { get; set; }
            public int BENZERLIK { get; set; }   // yüzde
        }

        private class Ornek { public string Etiket, Kategori; public List<string> Kelimeler; }

        private class Sinif
        {
            public string Kategori;
            public int BelgeSayisi;
            public int KelimeToplami;
            public readonly Dictionary<string, int> Sayac = new Dictionary<string, int>();
        }

        private readonly Dictionary<string, Sinif> siniflar = new Dictionary<string, Sinif>();
        private readonly HashSet<string> sozluk = new HashSet<string>();
        private readonly List<Kayit> kayitlar;
        private int toplamBelge;

        public int BilgiBankasiOrnek { get; private set; }
        public int KayitOrnek { get; private set; }
        public int SinifSayisi => siniflar.Count;
        public int SozlukBuyuklugu => sozluk.Count;

        // ------------------------------------------------------------------ metin işleme
        /// <summary>
        /// Metni küçük harfe çevirir, kelimelere ayırır, gereksiz kelimeleri atar ve kök bulur.
        /// Türkçe eklemeli bir dil olduğu için basit kök: kelimenin ilk 4 harfi
        /// (ısınıyor / ısınma → "ısın", açılmıyor / açılış → "açıl").
        /// </summary>
        public static List<string> Kelimeler(string metin)
        {
            var sonuc = new List<string>();
            if (string.IsNullOrWhiteSpace(metin)) return sonuc;
            var parca = new System.Text.StringBuilder();
            foreach (char c in metin.ToLower(Tr) + " ")
            {
                if (char.IsLetterOrDigit(c)) { parca.Append(c); continue; }
                if (parca.Length >= 2)
                {
                    string k = parca.ToString();
                    if (!Durak.Contains(k)) sonuc.Add(k.Length > 4 ? k.Substring(0, 4) : k);
                }
                parca.Clear();
            }
            return sonuc;
        }

        // ------------------------------------------------------------------ eğitim
        public YerelAi(List<Kayit> veritabaniKayitlari)
        {
            kayitlar = veritabaniKayitlari;
            var ornekler = new List<Ornek>();

            // 1) Bilgi bankası örnekleri
            foreach (var t in ArizaBilgiBankasi.Tanimlar)
                ornekler.Add(new Ornek { Etiket = t.Neden, Kategori = t.Kategori, Kelimeler = Kelimeler(t.AnahtarKelimeler + " " + t.Neden + " " + t.Aciklama) });
            BilgiBankasiOrnek = ornekler.Count;

            // 2) Veritabanındaki çözülmüş servis kayıtları (şikâyet → teknisyenin tespit ettiği sorun)
            foreach (var k in kayitlar.Where(k => !string.IsNullOrWhiteSpace(k.SORUN) && !string.IsNullOrWhiteSpace(k.ARIZA) && !k.SORUN.StartsWith("[AI]")))
                ornekler.Add(new Ornek { Etiket = EtiketeEsle(k.SORUN, k.KATEGORI), Kategori = k.KATEGORI, Kelimeler = Kelimeler(k.ARIZA + " " + k.SORUN) });
            KayitOrnek = ornekler.Count - BilgiBankasiOrnek;

            // 3) Naive Bayes sayaçları
            foreach (var o in ornekler)
            {
                Sinif s;
                if (!siniflar.TryGetValue(o.Etiket, out s)) siniflar[o.Etiket] = s = new Sinif { Kategori = o.Kategori };
                s.BelgeSayisi++;
                foreach (string w in o.Kelimeler)
                {
                    int n; s.Sayac.TryGetValue(w, out n); s.Sayac[w] = n + 1;
                    s.KelimeToplami++;
                    sozluk.Add(w);
                }
            }
            toplamBelge = ornekler.Count;
        }

        /// <summary>Teknisyenin yazdığı sorun, bilgi bankasındaki bir nedenle aynı kategoride ve ortak kelimeli ise o nedene bağlanır.</summary>
        private static string EtiketeEsle(string sorun, string kategori)
        {
            var ks = new HashSet<string>(Kelimeler(sorun));
            var aday = ArizaBilgiBankasi.Tanimlar
                .Where(t => KategoriAyni(t.Kategori, kategori))
                .Select(t => new { t.Neden, Ortak = Kelimeler(t.Neden + " " + t.AnahtarKelimeler).Distinct().Count(ks.Contains) })
                .OrderByDescending(x => x.Ortak).FirstOrDefault();
            return aday != null && aday.Ortak >= 1 ? aday.Neden : sorun.Trim();
        }

        /// <summary>Kategori adını karşılaştırılabilir anahtara çevirir: "BILGISAYAR" = "Bilgisayar", "TV" = "Televizyon".</summary>
        private static string KatAnahtar(string k)
        {
            if (string.IsNullOrWhiteSpace(k)) return "";
            var sb = new System.Text.StringBuilder();
            foreach (char c in k.Trim().ToLower(Tr))
                sb.Append(c == 'ı' ? 'i' : c == 'ş' ? 's' : c == 'ç' ? 'c' : c == 'ğ' ? 'g' : c == 'ü' ? 'u' : c == 'ö' ? 'o' : c);
            string ilk = sb.ToString().Split(' ')[0];
            return ilk == "tv" || ilk.StartsWith("telev") ? "televizyon" : ilk;
        }

        private static bool KategoriAyni(string a, string b)
        {
            string x = KatAnahtar(a);
            return x.Length > 0 && x == KatAnahtar(b);
        }

        // ------------------------------------------------------------------ tahmin
        /// <summary>
        /// Naive Bayes: P(neden | kelimeler) ∝ P(neden) × Π P(kelime | neden).
        /// Sayıların küçülmemesi için logaritma kullanılır; görülmemiş kelimeler için Laplace (+1) düzeltmesi yapılır.
        /// </summary>
        public List<KeyValuePair<string, double>> Tahmin(string metin, string kategori, int adet = 3)
        {
            var kelimeler = Kelimeler(metin).Where(sozluk.Contains).ToList();
            int V = sozluk.Count;
            var skor = new Dictionary<string, double>();
            foreach (var kv in siniflar)
            {
                var s = kv.Value;
                double log = Math.Log((double)s.BelgeSayisi / toplamBelge);
                if (!string.IsNullOrEmpty(kategori))
                    log += KategoriAyni(s.Kategori, kategori) ? Math.Log(3) : Math.Log(0.15);   // aynı kategorideki nedenleri öne çıkar
                foreach (string w in kelimeler)
                {
                    int n; s.Sayac.TryGetValue(w, out n);
                    log += Math.Log((n + 1.0) / (s.KelimeToplami + V));
                }
                skor[kv.Key] = log;
            }
            // Kategori verilmediyse önce cihaz türünü (kategori) tahmin et: her kategorinin toplam olasılığına bak.
            // Bir kategori baskınsa (%50+) tahmini o kategoriye göre yeniden yap (örn. "laptop" → Bilgisayar).
            if (string.IsNullOrEmpty(kategori) && kelimeler.Count > 0)
            {
                double m = skor.Values.Max();
                var katOlasilik = siniflar.Where(kv => !string.IsNullOrEmpty(kv.Value.Kategori))
                    .GroupBy(kv => KatAnahtar(kv.Value.Kategori))
                    .Select(g => new { Kat = g.First().Value.Kategori, P = g.Sum(kv => Math.Exp(skor[kv.Key] - m)) }).ToList();
                double tp = skor.Values.Sum(v => Math.Exp(v - m));
                var enIyi = katOlasilik.OrderByDescending(k => k.P).First();
                if (!string.IsNullOrEmpty(enIyi.Kat) && enIyi.P / tp >= 0.5) return Tahmin(metin, enIyi.Kat, adet);
            }
            // Olasılığa çevirme (softmax). T sıcaklığı yüzdeleri yumuşatır (Naive Bayes aşırı emin olmaya eğilimlidir).
            double enBuyuk = skor.Values.Max(), T = 2.0;
            var us = skor.ToDictionary(k => k.Key, k => Math.Exp((k.Value - enBuyuk) / T));
            double toplam = us.Values.Sum();
            return us.OrderByDescending(k => k.Value).Take(adet)
                     .Select(k => new KeyValuePair<string, double>(k.Key, k.Value / toplam)).ToList();
        }

        /// <summary>TF-IDF vektörleri ve kosinüs benzerliği ile en benzer geçmiş kayıtları bulur.</summary>
        public List<Benzer> Benzerler(string metin, int? haricId, int adet = 5)
        {
            var belgeler = kayitlar.Where(k => k.ISLEMID != haricId && !string.IsNullOrWhiteSpace(k.ARIZA))
                                   .Select(k => new { Kayit = k, Kelime = Kelimeler(k.ARIZA + " " + k.SORUN) }).ToList();
            if (belgeler.Count == 0) return new List<Benzer>();
            int N = belgeler.Count;
            var df = new Dictionary<string, int>();
            foreach (var b in belgeler) foreach (string w in b.Kelime.Distinct()) { int n; df.TryGetValue(w, out n); df[w] = n + 1; }
            Func<List<string>, Dictionary<string, double>> vektor = ks =>
                ks.GroupBy(w => w).ToDictionary(g => g.Key, g =>
                {
                    int d; df.TryGetValue(g.Key, out d);
                    return g.Count() * (Math.Log((N + 1.0) / (d + 1.0)) + 1);   // tf × idf
                });
            var sorgu = vektor(Kelimeler(metin));
            return belgeler.Select(b => new { b.Kayit, Benzerlik = Kosinus(sorgu, vektor(b.Kelime)) })
                .Where(x => x.Benzerlik > 0.05).OrderByDescending(x => x.Benzerlik).Take(adet)
                .Select(x => new Benzer
                {
                    ISLEMID = x.Kayit.ISLEMID, URUN = x.Kayit.URUN, MARKA = x.Kayit.MARKA, ARIZA = x.Kayit.ARIZA,
                    SORUN = x.Kayit.SORUN, ISLEMLER = x.Kayit.ISLEMLER, BENZERLIK = (int)Math.Round(x.Benzerlik * 100)
                }).ToList();
        }

        private static double Kosinus(Dictionary<string, double> a, Dictionary<string, double> b)
        {
            double carpim = a.Where(k => b.ContainsKey(k.Key)).Sum(k => k.Value * b[k.Key]);
            double na = Math.Sqrt(a.Values.Sum(v => v * v)), nb = Math.Sqrt(b.Values.Sum(v => v * v));
            return na == 0 || nb == 0 ? 0 : carpim / (na * nb);
        }

        // ------------------------------------------------------------------ arıza analizi (sonuç sözlüğü)
        public Dictionary<string, object> Analiz(string ariza, string urun, string kategori, int? haricId, out List<Benzer> benzerler)
        {
            benzerler = Benzerler(ariza, haricId);
            var tahminler = Tahmin(ariza, kategori);
            var bilinen = new HashSet<string>(Kelimeler(ariza).Where(sozluk.Contains));
            var sonuc = new Dictionary<string, object>();

            if (bilinen.Count == 0)
            {
                sonuc["ozet"] = "Şikâyet metnindeki kelimeler modelin öğrendiği hiçbir arızayla eşleşmedi. Lütfen belirtileri biraz daha ayrıntılı yazın (örn. 'açılmıyor', 'ısınıyor', 'su almıyor').";
                sonuc["aciliyet"] = "Belirsiz";
                return sonuc;
            }

            var ilk = tahminler[0];
            var tanim = ArizaBilgiBankasi.Tanimlar.FirstOrDefault(t => t.Neden == ilk.Key);
            var gecmis = kayitlar.Where(k => !string.IsNullOrEmpty(k.SORUN) && EtiketeEsle(k.SORUN, k.KATEGORI) == ilk.Key).ToList();

            // olası nedenler
            sonuc["olasiNedenler"] = tahminler.Select(t =>
            {
                var tt = ArizaBilgiBankasi.Tanimlar.FirstOrDefault(x => x.Neden == t.Key);
                int adet = kayitlar.Count(k => !string.IsNullOrEmpty(k.SORUN) && EtiketeEsle(k.SORUN, k.KATEGORI) == t.Key);
                string ack = (tt != null ? tt.Aciklama : "Geçmiş servis kayıtlarından öğrenildi.") + (adet > 0 ? " (Serviste " + adet + " benzer kayıt var.)" : "");
                return (object)new Dictionary<string, object> { { "neden", t.Key }, { "olasilik", (int)Math.Round(t.Value * 100) }, { "aciklama", ack } };
            }).ToArray();

            // çözüm adımları: bilgi bankası + en benzer geçmiş kaydın yaptığı işlem
            var adimlar = new List<object>();
            if (tanim != null) adimlar.AddRange(tanim.Adimlar);
            var enBenzer = benzerler.FirstOrDefault(b => !string.IsNullOrWhiteSpace(b.ISLEMLER));
            if (enBenzer != null)
                adimlar.Add("Benzer kayıt TS-" + enBenzer.ISLEMID.ToString("0000") + " (" + enBenzer.URUN + ", %" + enBenzer.BENZERLIK + " benzer) bu şekilde çözülmüştü: " + enBenzer.ISLEMLER);
            if (adimlar.Count == 0 && gecmis.Any(g => !string.IsNullOrEmpty(g.ISLEMLER)))
                adimlar.Add(gecmis.First(g => !string.IsNullOrEmpty(g.ISLEMLER)).ISLEMLER);
            sonuc["cozumAdimlari"] = adimlar.ToArray();
            sonuc["gerekliParcalar"] = tanim != null ? tanim.Parcalar.Cast<object>().ToArray() : new object[0];

            // süre ve maliyet: bilgi bankası + geçmiş kayıtların gerçek ortalaması
            var sureler = gecmis.Where(g => g.SURE_GUN != null).Select(g => g.SURE_GUN.Value).ToList();
            var ucretler = gecmis.Where(g => g.UCRET != null && g.UCRET > 0).Select(g => g.UCRET.Value).ToList();
            sonuc["tahminiSure"] = (tanim != null ? tanim.Sure : "Belirsiz") + (sureler.Count > 0 ? "  (serviste ortalama " + sureler.Average().ToString("0.#") + " gün)" : "");
            sonuc["tahminiMaliyet"] = (tanim != null ? tanim.Maliyet : "Belirsiz") + (ucretler.Count > 0 ? "  (geçmiş ortalama " + ucretler.Average().ToString("N0") + " TL)" : "");

            // aciliyet ve güvenlik
            string kucuk = (ariza ?? "").ToLower(Tr);
            var tehlike = TehlikeKelimeleri.Where(kucuk.Contains).ToList();
            sonuc["aciliyet"] = tehlike.Count > 0 ? "Yüksek" : (tanim != null ? tanim.Aciliyet : "Orta");
            string guvenlik = tanim != null ? tanim.Guvenlik : "";
            if (tehlike.Count > 0) guvenlik = ("Şikâyette risk belirten ifade var (" + string.Join(", ", tehlike) + "). Cihazı enerjiden ayırın ve kullanmayın. " + guvenlik).Trim();
            sonuc["guvenlikUyarisi"] = guvenlik;

            int yuzde = (int)Math.Round(ilk.Value * 100);
            sonuc["ozet"] = "Şikâyette geçen ifadelere göre en olası arıza nedeni %" + yuzde + " olasılıkla \"" + ilk.Key + "\". "
                          + "Model " + (BilgiBankasiOrnek + KayitOrnek) + " örnekle eğitildi (" + BilgiBankasiOrnek + " bilgi bankası + "
                          + KayitOrnek + " servis kaydı); şikâyetteki " + bilinen.Count + " kelime kökü tanındı"
                          + (benzerler.Count > 0 ? ", " + benzerler.Count + " benzer geçmiş kayıt bulundu." : ".");
            sonuc["musteriyeMesaj"] = "Sayın müşterimiz, " + (string.IsNullOrEmpty(urun) ? "cihazınızın" : urun + " cihazınızın")
                          + " ön incelemesinde olası arıza nedeni \"" + ilk.Key + "\" olarak değerlendirilmiştir. Tahmini onarım süresi "
                          + (tanim != null ? tanim.Sure : "teknik incelemeye göre belirlenecek") + ", tahmini ücret " + (tanim != null ? tanim.Maliyet : "incelemeden sonra bildirilecek")
                          + " aralığındadır. Kesin bilgi teknik inceleme tamamlandığında tarafınıza iletilecektir.";
            return sonuc;
        }

        // ------------------------------------------------------------------ tüm kayıtların analizi
        public Dictionary<string, object> GenelAnaliz(List<KeyValuePair<string, int>> kritikStok)
        {
            var d = new Dictionary<string, object>();
            int toplam = kayitlar.Count;
            var siniflanan = kayitlar.Where(k => !string.IsNullOrWhiteSpace(k.ARIZA))
                .Select(k => new { k, Neden = !string.IsNullOrEmpty(k.SORUN) ? EtiketeEsle(k.SORUN, k.KATEGORI) : Tahmin(k.ARIZA, k.KATEGORI, 1)[0].Key }).ToList();
            var sureler = kayitlar.Where(k => k.SURE_GUN != null).Select(k => k.SURE_GUN.Value).ToList();
            double ortSure = sureler.Count > 0 ? sureler.Average() : 0;
            int parca = kayitlar.Count(k => k.DURUM == "Parça Bekliyor");
            var kategori = kayitlar.GroupBy(k => k.KATEGORI).OrderByDescending(g => g.Count()).FirstOrDefault();
            var marka = kayitlar.GroupBy(k => k.MARKA).OrderByDescending(g => g.Count()).FirstOrDefault();

            d["ozet"] = toplam + " servis kaydı model tarafından incelendi. Her kayıt arıza nedenine göre sınıflandırıldı (çözülmemiş kayıtlar Naive Bayes ile tahmin edildi). "
                      + "Ortalama onarım süresi " + ortSure.ToString("0.0") + " gün.";

            var bulgular = new List<object>();
            if (kategori != null) bulgular.Add("En çok arıza gelen kategori: " + kategori.Key + " (" + kategori.Count() + " kayıt, %" + (100 * kategori.Count() / Math.Max(1, toplam)) + ").");
            if (marka != null) bulgular.Add("En çok servise gelen marka: " + marka.Key + " (" + marka.Count() + " kayıt).");
            bulgular.Add("Parça bekleyen kayıt sayısı: " + parca + " (%" + (100 * parca / Math.Max(1, toplam)) + ").");
            bulgular.Add("Teslim edilen kayıtlarda ortalama onarım süresi " + ortSure.ToString("0.0") + " gün.");
            d["onemliBulgular"] = bulgular.ToArray();

            var tekrar = siniflanan.GroupBy(x => x.Neden).OrderByDescending(g => g.Count()).Take(5).ToList();
            d["tekrarlayanArizalar"] = tekrar.Select(g => (object)(g.Key + " — " + g.Count() + " kayıt (" + string.Join(", ", g.Select(x => x.k.URUN).Distinct().Take(3)) + ")")).ToArray();

            var stok = new List<object>();
            foreach (var g in tekrar)
            {
                var t = ArizaBilgiBankasi.Tanimlar.FirstOrDefault(x => x.Neden == g.Key);
                if (t != null && t.Parcalar.Length > 0) stok.Add(g.Key + " sık görülüyor: " + string.Join(", ", t.Parcalar) + " stoğu bulundurun.");
            }
            foreach (var k in kritikStok) stok.Add("\"" + k.Key + "\" kritik seviyede (stok: " + k.Value + "), sipariş verin.");
            d["stokOnerileri"] = stok.ToArray();

            var oneri = new List<object>();
            if (ortSure > 4) oneri.Add("Ortalama onarım süresi " + ortSure.ToString("0.0") + " gün; sık kullanılan parçaları önceden stoklayarak süre kısaltılabilir.");
            if (parca > 0) oneri.Add(parca + " kayıt parça bekliyor; tedarikçi teslim sürelerini takip edin ve müşteriye SMS ile bilgi verin.");
            if (kategori != null) oneri.Add(kategori.Key + " kategorisinde uzmanlaşmış teknisyen sayısını artırmak iş yükünü dengeleyebilir.");
            oneri.Add("Teknisyenlerin arıza tespitini (sorun alanı) eksiksiz girmesi, modelin tahmin doğruluğunu artırır.");
            d["iyilestirmeOnerileri"] = oneri.ToArray();
            return d;
        }

        // ------------------------------------------------------------------ sözlük okuma yardımcıları
        public static string Metin(Dictionary<string, object> d, string alan)
        {
            object v;
            return d != null && d.TryGetValue(alan, out v) && v != null ? Convert.ToString(v) : "";
        }

        public static IEnumerable<object> Liste(Dictionary<string, object> d, string alan)
        {
            object v;
            return d != null && d.TryGetValue(alan, out v) && v is object[] ? (object[])v : new object[0];
        }
    }
}
