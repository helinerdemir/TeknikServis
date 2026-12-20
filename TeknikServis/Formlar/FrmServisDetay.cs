using System;
using System.Linq;
using DevExpress.XtraEditors;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Bir servis kaydının ayrıntıları: teknisyenin arıza tespitleri / yaptığı işlemler (TBLARIZADETAY)
    /// ve müşterinin web sitesinden göreceği takip geçmişi (TBLURUNTAKIP).
    /// </summary>
    public partial class FrmServisDetay : XtraForm
    {
        private readonly int islemId;

        public FrmServisDetay(int islemId)
        {
            InitializeComponent();
            this.islemId = islemId;
        }

        private void FrmServisDetay_Load(object sender, EventArgs e)
        {
            Gorunum.GridAyarla(viewAriza);
            Gorunum.GridAyarla(viewTakip);
            viewAriza.OptionsFind.AlwaysVisible = false;
            viewTakip.OptionsFind.AlwaysVisible = false;
            viewAriza.OptionsView.ShowGroupPanel = false;
            viewTakip.OptionsView.ShowGroupPanel = false;
            BilgiYukle();
            Listele();
        }

        private void BilgiYukle()
        {
            using (var db = new DbTeknikServisEntities())
            {
                var k = db.TBLURUNKABUL.Find(islemId);
                Text = "Servis Detayı - İşlem No: " + islemId;
                lblBilgi.Text = string.Format(
                    "Ürün: {0} ({1})     Seri No: {2}     Durum: {3}\r\nMüşteri: {4} {5}  -  {6}     Geliş: {7:dd.MM.yyyy}\r\nŞikâyet: {8}",
                    k.TBLURUN?.AD, k.TBLURUN?.MARKA, k.SERINO, k.DURUM,
                    k.TBLCARI?.AD, k.TBLCARI?.SOYAD, k.TBLCARI?.TELEFON, k.GELISTARIH, k.ARIZA);
            }
        }

        private void Listele()
        {
            using (var db = new DbTeknikServisEntities())
            {
                gridAriza.DataSource = db.TBLARIZADETAY.Where(a => a.ISLEMID == islemId).OrderBy(a => a.ARIZAID)
                    .Select(a => new { a.ARIZAID, a.TARIH, a.SORUN, a.ACIKLAMA, a.ISLEMLER, a.ONFIYAT, a.NETFIYAT }).ToList();
                gridTakip.DataSource = db.TBLURUNTAKIP.Where(t => t.ISLEMID == islemId)
                    .OrderByDescending(t => t.TARIH).ThenByDescending(t => t.TAKIPID)
                    .Select(t => new { t.TAKIPID, t.TARIH, t.DURUM }).ToList();
            }
            Gorunum.Basliklar(viewAriza, "ARIZAID", "No", "TARIH", "Tarih", "SORUN", "Sorun", "ACIKLAMA", "Açıklama",
                "ISLEMLER", "Yapılan İşlemler", "ONFIYAT", "Ön Fiyat", "NETFIYAT", "Net Fiyat");
            Gorunum.ParaKolonu(viewAriza, "ONFIYAT", "NETFIYAT");
            Gorunum.KolonGizle(viewAriza, "ARIZAID");
            Gorunum.Basliklar(viewTakip, "TARIH", "Tarih", "DURUM", "Durum / Not");
            Gorunum.KolonGizle(viewTakip, "TAKIPID");
        }

        private void BtnArizaEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSorun.Text)) { Gorunum.Uyari("Tespit edilen sorunu yazın."); return; }
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLARIZADETAY.Add(new TBLARIZADETAY
                    {
                        ISLEMID = islemId,
                        SORUN = txtSorun.Text.Trim(),
                        ACIKLAMA = txtAciklama.Text.Trim(),
                        ISLEMLER = memoIslemler.Text.Trim(),
                        ONFIYAT = calcOnFiyat.Value,
                        NETFIYAT = calcNetFiyat.Value == 0 ? (decimal?)null : calcNetFiyat.Value,
                        TARIH = DateTime.Now
                    });
                    db.SaveChanges();
                }
                txtSorun.Text = txtAciklama.Text = memoIslemler.Text = string.Empty;
                calcOnFiyat.Value = calcNetFiyat.Value = 0;
                Listele();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnArizaSil_Click(object sender, EventArgs e)
        {
            object id = viewAriza.GetFocusedRowCellValue("ARIZAID");
            if (id == null) { Gorunum.Uyari("Silinecek satırı seçin."); return; }
            if (!Gorunum.Onay("Seçili arıza detayı silinsin mi?")) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLARIZADETAY.Remove(db.TBLARIZADETAY.Find(Convert.ToInt32(id)));
                    db.SaveChanges();
                }
                Listele();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnTakipEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTakipNot.Text)) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    var k = db.TBLURUNKABUL.Find(islemId);
                    db.TBLURUNTAKIP.Add(new TBLURUNTAKIP { ISLEMID = islemId, URUN = k.URUN, DURUM = txtTakipNot.Text.Trim(), TARIH = DateTime.Now });
                    db.SaveChanges();
                }
                txtTakipNot.Text = string.Empty;
                Listele();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnAiAnaliz_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmAiAsistan(islemId) { Text = "AI Arıza Asistanı - İşlem No: " + islemId, WindowState = System.Windows.Forms.FormWindowState.Maximized })
                frm.ShowDialog(this);
            Listele();   // AI önerisi eklendiyse listede görünsün
        }
    }
}
