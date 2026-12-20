using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Faturalar (ana-detay yapısı): üstte fatura başlıkları (TBLFATURABILGI), altta seçili faturanın kalemleri (TBLFATURADETAY).
    /// Fatura silinince kalemleri veritabanında CASCADE ile silinir.
    /// </summary>
    public partial class FrmFaturalar : XtraForm
    {
        private int? seciliId;
        private GridControl gridKalem;
        private GridView viewKalem;
        private TextEdit txtKalemUrun;
        private SpinEdit spinKalemAdet;
        private CalcEdit calcKalemFiyat;
        private LabelControl lblToplam;

        public FrmFaturalar()
        {
            InitializeComponent();
            KalemPaneliOlustur();
        }

        private void KalemPaneliOlustur()
        {
            var grp = new GroupControl { Text = "Fatura Kalemleri", Dock = DockStyle.Bottom, Height = 250 };
            // Araç çubuğu: genişlik yetmezse düğmeler alt satıra geçer
            var ust = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, Padding = new Padding(4, 6, 4, 2) };
            txtKalemUrun = new TextEdit { Location = new Point(8, 10), Size = new Size(220, 28) };
            txtKalemUrun.Properties.NullValuePrompt = "Ürün / hizmet adı";
            txtKalemUrun.Properties.MaxLength = 50;
            spinKalemAdet = new SpinEdit { Location = new Point(236, 10), Size = new Size(70, 28) };
            spinKalemAdet.Properties.IsFloatValue = false; spinKalemAdet.Properties.MinValue = 1; spinKalemAdet.Properties.MaxValue = 9999; spinKalemAdet.Value = 1;
            calcKalemFiyat = new CalcEdit { Location = new Point(314, 10), Size = new Size(110, 28) };
            calcKalemFiyat.Properties.NullValuePrompt = "Birim fiyat";
            var btnEkle = new SimpleButton { Text = "Kalem Ekle", Location = new Point(432, 8), Size = new Size(100, 32) };
            var btnSil = new SimpleButton { Text = "Kalemi Sil", Location = new Point(538, 8), Size = new Size(100, 32) };
            var btnYazdir = new SimpleButton { Text = "Faturayı Yazdır", Location = new Point(644, 8), Size = new Size(130, 32) };
            btnYazdir.Appearance.BackColor = Renk.Mor; btnYazdir.Appearance.ForeColor = Color.White;
            btnYazdir.Appearance.Options.UseBackColor = btnYazdir.Appearance.Options.UseForeColor = true;
            btnYazdir.Click += (s, e) =>
            {
                if (seciliId == null) { Gorunum.Uyari("Önce bir fatura seçin."); return; }
                (ParentForm as FrmAnaForm)?.FaturaYazdir(seciliId.Value);
            };
            lblToplam = new LabelControl { Margin = new Padding(12, 10, 4, 4) };
            lblToplam.Appearance.Font = new Font("Segoe UI Semibold", 11F);
            lblToplam.Appearance.ForeColor = Renk.Mor;
            btnEkle.Click += BtnKalemEkle_Click;
            btnSil.Click += BtnKalemSil_Click;
            ust.Controls.AddRange(new Control[] { txtKalemUrun, spinKalemAdet, calcKalemFiyat, btnEkle, btnSil, btnYazdir, lblToplam });
            gridKalem = new GridControl { Dock = DockStyle.Fill };
            viewKalem = new GridView(gridKalem);
            gridKalem.MainView = viewKalem;
            Gorunum.GridAyarla(viewKalem);
            viewKalem.OptionsFind.AlwaysVisible = false;
            viewKalem.OptionsView.ShowGroupPanel = false;
            grp.Controls.Add(gridKalem);
            grp.Controls.Add(ust);
            Controls.Add(grp);
            // yerleşim sırası: başlık üstte, detay paneli sağda, kalemler altta, fatura listesi kalan alanda
            grp.BringToFront();
            gridControl.BringToFront();
        }

        private void FrmFaturalar_Load(object sender, EventArgs e)
        {
            Gorunum.GridAyarla(gridView);
            gridView.RowClick += (s, ev) => GridView_FocusedRowChanged(s, null);
            using (var db = new DbTeknikServisEntities())
            {
                Doldur(lkpCari, db.TBLCARI.OrderBy(c => c.AD).Select(c => new { c.ID, AD = c.AD + " " + c.SOYAD }).ToList(), "Müşteri");
                Doldur(lkpPersonel, db.TBLPERSONEL.OrderBy(p => p.AD).Select(p => new { p.ID, AD = p.AD + " " + p.SOYAD }).ToList(), "Personel");
            }
            lkpCari.EditValueChanged += (s, ev) =>
            {
                if (seciliId != null || lkpCari.EditValue == null) return;
                using (var db = new DbTeknikServisEntities())
                    txtVergiDairesi.Text = db.TBLCARI.Find(Convert.ToInt32(lkpCari.EditValue))?.VERGIDAIRESI;
            };
            Listele();
            if (seciliId == null) Temizle();
        }

        private static void Doldur(LookUpEdit lkp, object kaynak, string baslik)
        {
            lkp.Properties.DataSource = kaynak;
            lkp.Properties.DisplayMember = "AD";
            lkp.Properties.ValueMember = "ID";
            lkp.Properties.Columns.Clear();
            lkp.Properties.Columns.Add(new LookUpColumnInfo("AD", baslik));
        }

        private void Listele()
        {
            using (var db = new DbTeknikServisEntities())
            {
                gridControl.DataSource = (from f in db.TBLFATURABILGI
                                          orderby f.TARIH descending, f.ID descending
                                          select new
                                          {
                                              f.ID,
                                              FATURANO = f.SERI + "-" + f.SIRANO,
                                              f.TARIH,
                                              f.SAAT,
                                              MUSTERI = f.TBLCARI.AD + " " + f.TBLCARI.SOYAD,
                                              PERSONEL = f.TBLPERSONEL.AD + " " + f.TBLPERSONEL.SOYAD,
                                              KALEM = f.TBLFATURADETAY.Count(),
                                              TOPLAM = f.TBLFATURADETAY.Sum(d => (decimal?)d.TUTAR) ?? 0
                                          }).ToList();
            }
            Gorunum.Basliklar(gridView, "ID", "No", "FATURANO", "Fatura No", "TARIH", "Tarih", "SAAT", "Saat", "MUSTERI", "Müşteri",
                "PERSONEL", "Düzenleyen", "KALEM", "Kalem", "TOPLAM", "Toplam");
            Gorunum.ParaKolonu(gridView, "TOPLAM");
            Gorunum.KolonGizle(gridView, "ID");
        }

        /// <summary>Listeyi yeniler ve verilen faturayı tekrar seçili yapar.</summary>
        private void Sec(int id)
        {
            Listele();
            int satir = gridView.LocateByValue("ID", id);
            if (satir >= 0) gridView.FocusedRowHandle = satir;
            seciliId = id;
            KalemleriListele();
        }

        private void KalemleriListele()
        {
            if (seciliId == null) { gridKalem.DataSource = null; lblToplam.Text = ""; return; }
            using (var db = new DbTeknikServisEntities())
            {
                var kalemler = db.TBLFATURADETAY.Where(d => d.FATURAID == seciliId.Value)
                    .Select(d => new { d.FATURADETAYID, d.URUN, d.ADET, d.FIYAT, d.TUTAR }).ToList();
                gridKalem.DataSource = kalemler;
                lblToplam.Text = "Fatura toplamı: " + kalemler.Sum(k => k.TUTAR ?? 0).ToString("c2");
            }
            Gorunum.Basliklar(viewKalem, "FATURADETAYID", "No", "URUN", "Ürün / Hizmet", "ADET", "Adet", "FIYAT", "Birim Fiyat", "TUTAR", "Tutar");
            Gorunum.ParaKolonu(viewKalem, "FIYAT", "TUTAR");
            Gorunum.KolonGizle(viewKalem, "FATURADETAYID");
        }

        private void GridView_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            object id = gridView.GetFocusedRowCellValue("ID");
            if (id == null) return;
            seciliId = Convert.ToInt32(id);
            using (var db = new DbTeknikServisEntities())
            {
                var f = db.TBLFATURABILGI.Find(seciliId.Value);
                if (f == null) return;
                txtSeri.Text = f.SERI; txtSiraNo.Text = f.SIRANO; dateTarih.EditValue = f.TARIH; txtSaat.Text = f.SAAT;
                lkpCari.EditValue = f.CARI; lkpPersonel.EditValue = f.PERSONEL; txtVergiDairesi.Text = f.VERGIDAIRE;
            }
            KalemleriListele();
        }

        private bool Gecerli()
        {
            if (string.IsNullOrWhiteSpace(txtSeri.Text) || string.IsNullOrWhiteSpace(txtSiraNo.Text))
            { Gorunum.Uyari("Seri ve sıra no boş olamaz."); return false; }
            if (txtSeri.Text.Trim().Length > 1) { Gorunum.Uyari("Seri tek harf olmalı (örn. A)."); return false; }
            if (lkpCari.EditValue == null || lkpPersonel.EditValue == null) { Gorunum.Uyari("Müşteri ve personel seçilmelidir."); return false; }
            return true;
        }

        private void FormdanAktar(TBLFATURABILGI f)
        {
            f.SERI = txtSeri.Text.Trim().ToUpper(); f.SIRANO = txtSiraNo.Text.Trim();
            f.TARIH = dateTarih.EditValue as DateTime? ?? DateTime.Today; f.SAAT = txtSaat.Text.Trim();
            f.CARI = Convert.ToInt32(lkpCari.EditValue); f.PERSONEL = Convert.ToInt16(lkpPersonel.EditValue);
            f.VERGIDAIRE = txtVergiDairesi.Text.Trim();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (!Gecerli()) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    var f = new TBLFATURABILGI();
                    FormdanAktar(f);
                    db.TBLFATURABILGI.Add(f);
                    db.SaveChanges();
                    seciliId = f.ID;
                }
                Sec(seciliId.Value);
                Gorunum.Bilgi("Fatura oluşturuldu. Şimdi alttan kalem ekleyebilirsiniz.");
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir fatura seçin."); return; }
            if (!Gecerli()) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    FormdanAktar(db.TBLFATURABILGI.Find(seciliId.Value));
                    db.SaveChanges();
                }
                Listele();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir fatura seçin."); return; }
            if (!Gorunum.Onay("Fatura ve tüm kalemleri silinsin mi?")) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLFATURABILGI.Remove(db.TBLFATURABILGI.Find(seciliId.Value));
                    db.SaveChanges();
                }
                Temizle();
                Listele();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnTemizle_Click(object sender, EventArgs e) { Temizle(); }

        private void Temizle()
        {
            seciliId = null;
            txtSeri.Text = "A";
            using (var db = new DbTeknikServisEntities())
            {
                string son = db.TBLFATURABILGI.Where(f => f.SERI == "A").OrderByDescending(f => f.SIRANO).Select(f => f.SIRANO).FirstOrDefault();
                int n; txtSiraNo.Text = (int.TryParse(son, out n) ? n + 1 : 1).ToString("000000");
            }
            dateTarih.EditValue = DateTime.Today;
            txtSaat.Text = DateTime.Now.ToString("HH:mm");
            lkpCari.EditValue = lkpPersonel.EditValue = null;
            txtVergiDairesi.Text = string.Empty;
            KalemleriListele();
        }

        private void BtnKalemEkle_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce bir fatura seçin veya kaydedin."); return; }
            if (string.IsNullOrWhiteSpace(txtKalemUrun.Text) || calcKalemFiyat.Value <= 0) { Gorunum.Uyari("Ürün adı ve birim fiyat girin."); return; }
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    short adet = Convert.ToInt16(spinKalemAdet.Value);
                    db.TBLFATURADETAY.Add(new TBLFATURADETAY
                    {
                        FATURAID = seciliId.Value, URUN = txtKalemUrun.Text.Trim(), ADET = adet,
                        FIYAT = calcKalemFiyat.Value, TUTAR = calcKalemFiyat.Value * adet
                    });
                    db.SaveChanges();
                }
                txtKalemUrun.Text = string.Empty; spinKalemAdet.Value = 1; calcKalemFiyat.Value = 0;
                Sec(seciliId.Value);
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnKalemSil_Click(object sender, EventArgs e)
        {
            object id = viewKalem.GetFocusedRowCellValue("FATURADETAYID");
            if (id == null) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLFATURADETAY.Remove(db.TBLFATURADETAY.Find(Convert.ToInt32(id)));
                    db.SaveChanges();
                }
                Sec(seciliId.Value);
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }
    }
}
