using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Servis kaydı girerken listede olmayan müşteri veya ürünü ekranı terk etmeden eklemek için küçük pencere.
    /// Kaydedilince yeni kaydın ID'si YeniId'de döner.
    /// </summary>
    public class FrmHizliEkle : XtraForm
    {
        private readonly bool musteri;
        private TextEdit txt1, txt2, txt3, txt4;
        private LookUpEdit lkpKategori;
        private ComboBoxEdit cmbIl;
        public int? YeniId { get; private set; }

        private FrmHizliEkle(bool musteri, string onDeger)
        {
            this.musteri = musteri;
            Text = musteri ? "Yeni Müşteri Ekle" : "Yeni Ürün / Cihaz Ekle";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(400, musteri ? 400 : 340);
            int y = 16;
            if (musteri)
            {
                string ad = "", soyad = "";
                if (!string.IsNullOrWhiteSpace(onDeger))
                {
                    var p = onDeger.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    soyad = p.Length > 1 ? p[p.Length - 1] : "";
                    ad = p.Length > 1 ? string.Join(" ", p.Take(p.Length - 1)) : p[0];
                }
                txt1 = Alan("Ad *", ad, 30, ref y);
                txt2 = Alan("Soyad *", soyad, 30, ref y);
                txt3 = Alan("Cep telefonu (SMS için)", "", 20, ref y);
                txt4 = Alan("E-posta (mail için)", "", 50, ref y);
                Etiket("İl", ref y);
                cmbIl = new ComboBoxEdit { Location = new Point(20, y), Size = new Size(360, 28) };
                using (var db = new DbTeknikServisEntities())
                    cmbIl.Properties.Items.AddRange(db.TBLILLER.OrderBy(i => i.AD).Select(i => i.AD).ToArray());
                Controls.Add(cmbIl); y += 40;
            }
            else
            {
                txt1 = Alan("Ürün / cihaz adı *", onDeger ?? "", 50, ref y);
                txt2 = Alan("Marka *", "", 30, ref y);
                Etiket("Kategori *", ref y);
                lkpKategori = new LookUpEdit { Location = new Point(20, y), Size = new Size(360, 28) };
                using (var db = new DbTeknikServisEntities())
                    lkpKategori.Properties.DataSource = db.TBLKATEGORI.OrderBy(k => k.AD).Select(k => new { k.ID, k.AD }).ToList();
                lkpKategori.Properties.DisplayMember = "AD";
                lkpKategori.Properties.ValueMember = "ID";
                lkpKategori.Properties.Columns.Add(new LookUpColumnInfo("AD", "Kategori"));
                lkpKategori.Properties.NullText = "Seçiniz";
                Controls.Add(lkpKategori); y += 40;
                var not = new LabelControl { Location = new Point(20, y), Text = "Müşterinin getirdiği cihaz kayda eklenir (stok 0).\nFiyat ve stok sonra Ürünler ekranından düzenlenebilir." };
                not.Appearance.ForeColor = Renk.SoluYazi;
                Controls.Add(not); y += 44;
            }
            var kaydet = new SimpleButton { Text = "Kaydet ve Seç", Location = new Point(20, y + 6), Size = new Size(170, 36) };
            kaydet.Appearance.BackColor = Renk.Mor; kaydet.Appearance.ForeColor = Color.White;
            kaydet.Appearance.Options.UseBackColor = kaydet.Appearance.Options.UseForeColor = true;
            kaydet.Click += (s, e) => Kaydet();
            var iptal = new SimpleButton { Text = "Vazgeç", Location = new Point(210, y + 6), Size = new Size(170, 36), DialogResult = DialogResult.Cancel };
            Controls.Add(kaydet); Controls.Add(iptal);
            AcceptButton = kaydet; CancelButton = iptal;
            ClientSize = new Size(400, y + 60);
        }

        private void Etiket(string metin, ref int y)
        {
            var l = new LabelControl { Text = metin, Location = new Point(20, y) };
            Controls.Add(l);
            y += 20;
        }

        private TextEdit Alan(string baslik, string deger, int maks, ref int y)
        {
            Etiket(baslik, ref y);
            var t = new TextEdit { Location = new Point(20, y), Size = new Size(360, 28), Text = deger };
            t.Properties.MaxLength = maks;
            Controls.Add(t);
            y += 40;
            return t;
        }

        private void Kaydet()
        {
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    if (musteri)
                    {
                        string ad = txt1.Text.Trim(), soyad = txt2.Text.Trim(), tel = txt3.Text.Trim(), mail = txt4.Text.Trim();
                        if (ad.Length == 0 || soyad.Length == 0) { Gorunum.Uyari("Ad ve soyad gerekli."); return; }
                        if (tel.Length > 0 && Bildirim.TelefonDuzelt(tel) == null) { Gorunum.Uyari("Telefon 05xx xxx xx xx biçiminde olmalı."); return; }
                        if (mail.Length > 0 && !Bildirim.MailGecerli(mail)) { Gorunum.Uyari("E-posta adresi geçersiz."); return; }
                        if (db.TBLCARI.Any(c => c.AD == ad && c.SOYAD == soyad && (tel.Length == 0 || c.TELEFON == tel))
                            && !Gorunum.Onay(ad + " " + soyad + " adında bir müşteri zaten var. Yine de yeni müşteri olarak eklensin mi?")) return;
                        var c2 = new TBLCARI { AD = ad, SOYAD = soyad, TELEFON = tel, MAIL = mail, IL = cmbIl.Text, STATU = "Bireysel" };
                        db.TBLCARI.Add(c2);
                        db.SaveChanges();
                        YeniId = c2.ID;
                    }
                    else
                    {
                        string ad = txt1.Text.Trim(), marka = txt2.Text.Trim();
                        if (ad.Length == 0 || marka.Length == 0 || lkpKategori.EditValue == null) { Gorunum.Uyari("Ürün adı, marka ve kategori gerekli."); return; }
                        var u = db.TBLURUN.FirstOrDefault(x => x.AD == ad && x.MARKA == marka);
                        if (u == null)
                        {
                            u = new TBLURUN { AD = ad, MARKA = marka, KATEGORI = Convert.ToByte(lkpKategori.EditValue), STOK = 0, ALISFIYAT = 0, SATISFIYAT = 0, DURUM = true };
                            db.TBLURUN.Add(u);
                            db.SaveChanges();
                        }
                        YeniId = u.ID;
                    }
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        /// <summary>Yeni müşteri penceresini açar; eklenirse ID'sini döndürür.</summary>
        public static int? Musteri(IWin32Window sahip, string onDeger = null) => Ac(sahip, true, onDeger);

        /// <summary>Yeni ürün penceresini açar; eklenirse ID'sini döndürür.</summary>
        public static int? Urun(IWin32Window sahip, string onDeger = null) => Ac(sahip, false, onDeger);

        private static int? Ac(IWin32Window sahip, bool musteri, string onDeger)
        {
            using (var f = new FrmHizliEkle(musteri, onDeger))
                return f.ShowDialog(sahip) == DialogResult.OK ? f.YeniId : null;
        }
    }
}
