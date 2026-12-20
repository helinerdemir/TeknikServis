using System;
using System.Linq;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Ürün satışı. Satış kaydedilince veritabanındaki TRG_URUNHAREKET_STOKDUSUR tetikleyicisi stoğu düşürür;
    /// stok yetersizse tetikleyici hata verir ve satış geri alınır. Seçili satıştan tek tıkla fatura oluşturulabilir.
    /// </summary>
    public partial class FrmSatislar : XtraForm
    {
        private int? seciliId;

        public FrmSatislar()
        {
            InitializeComponent();
        }

        private void FrmSatislar_Load(object sender, EventArgs e)
        {
            Gorunum.GridAyarla(gridView);
            gridView.RowClick += (s, ev) => GridView_FocusedRowChanged(s, null);
            lkpUrun.EditValueChanged += (s, ev) => FiyatGetir();
            LookuplariDoldur();
            Listele();
            Temizle();
        }

        private void LookuplariDoldur()
        {
            using (var db = new DbTeknikServisEntities())
            {
                Doldur(lkpUrun, db.TBLURUN.Where(u => u.DURUM == true).OrderBy(u => u.AD)
                    .Select(u => new { u.ID, AD = u.AD + " (" + u.MARKA + ") - stok: " + u.STOK }).ToList(), "Ürün");
                Doldur(lkpCari, db.TBLCARI.OrderBy(c => c.AD).Select(c => new { c.ID, AD = c.AD + " " + c.SOYAD }).ToList(), "Müşteri");
                Doldur(lkpPersonel, db.TBLPERSONEL.OrderBy(p => p.AD).Select(p => new { p.ID, AD = p.AD + " " + p.SOYAD }).ToList(), "Personel");
            }
        }

        private static void Doldur(LookUpEdit lkp, object kaynak, string baslik)
        {
            lkp.Properties.DataSource = kaynak;
            lkp.Properties.DisplayMember = "AD";
            lkp.Properties.ValueMember = "ID";
            lkp.Properties.Columns.Clear();
            lkp.Properties.Columns.Add(new LookUpColumnInfo("AD", baslik));
        }

        private void FiyatGetir()
        {
            if (lkpUrun.EditValue == null || seciliId != null) return;
            using (var db = new DbTeknikServisEntities())
            {
                var u = db.TBLURUN.Find(Convert.ToInt32(lkpUrun.EditValue));
                if (u != null) calcBirimFiyat.Value = u.SATISFIYAT ?? 0;
            }
        }

        private void Listele()
        {
            using (var db = new DbTeknikServisEntities())
            {
                gridControl.DataSource = (from h in db.TBLURUNHAREKET
                                          orderby h.TARIH descending, h.HAREKETID descending
                                          select new
                                          {
                                              h.HAREKETID,
                                              h.TARIH,
                                              URUN = h.TBLURUN.AD,
                                              h.TBLURUN.MARKA,
                                              MUSTERI = h.TBLCARI.AD + " " + h.TBLCARI.SOYAD,
                                              PERSONEL = h.TBLPERSONEL.AD + " " + h.TBLPERSONEL.SOYAD,
                                              h.ADET,
                                              h.FIYAT,
                                              h.SERINO
                                          }).ToList();
                decimal toplam = db.TBLURUNHAREKET.Sum(h => (decimal?)h.FIYAT) ?? 0;
                lblBaslik.Text = "Satışlar      Toplam satış: " + toplam.ToString("c2");
            }
            Gorunum.Basliklar(gridView, "HAREKETID", "No", "TARIH", "Tarih", "URUN", "Ürün", "MARKA", "Marka", "MUSTERI", "Müşteri",
                "PERSONEL", "Personel", "ADET", "Adet", "FIYAT", "Toplam Tutar", "SERINO", "Seri No");
            Gorunum.ParaKolonu(gridView, "FIYAT");
        }

        private void GridView_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            object id = gridView.GetFocusedRowCellValue("HAREKETID");
            if (id == null) return;
            seciliId = Convert.ToInt32(id);
            using (var db = new DbTeknikServisEntities())
            {
                var h = db.TBLURUNHAREKET.Find(seciliId.Value);
                if (h == null) return;
                lkpUrun.EditValue = h.URUN; lkpCari.EditValue = h.MUSTERI; lkpPersonel.EditValue = h.PERSONEL;
                spinAdet.Value = h.ADET ?? 1;
                calcBirimFiyat.Value = (h.ADET ?? 0) > 0 ? (h.FIYAT ?? 0) / h.ADET.Value : (h.FIYAT ?? 0);
                txtSeriNo.Text = h.SERINO;
                dateTarih.EditValue = h.TARIH;
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (lkpUrun.EditValue == null || lkpCari.EditValue == null || lkpPersonel.EditValue == null)
            { Gorunum.Uyari("Ürün, müşteri ve personel seçilmelidir."); return; }
            if (spinAdet.Value < 1) { Gorunum.Uyari("Adet en az 1 olmalı."); return; }
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLURUNHAREKET.Add(new TBLURUNHAREKET
                    {
                        URUN = Convert.ToInt32(lkpUrun.EditValue),
                        MUSTERI = Convert.ToInt32(lkpCari.EditValue),
                        PERSONEL = Convert.ToInt16(lkpPersonel.EditValue),
                        ADET = Convert.ToInt16(spinAdet.Value),
                        FIYAT = calcBirimFiyat.Value * spinAdet.Value,
                        SERINO = txtSeriNo.Text.Trim().ToUpper(),
                        TARIH = dateTarih.EditValue as DateTime? ?? DateTime.Today
                    });
                    db.SaveChanges();   // stok, veritabanındaki tetikleyici ile düşer
                }
                Gorunum.Bilgi("Satış kaydedildi, stok güncellendi.");
                LookuplariDoldur();
                Listele();
                Temizle();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            Gorunum.Uyari("Stok tutarlılığı için satış kaydı güncellenmez. Hatalı satışı silip yeniden girin.");
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir satış seçin."); return; }
            if (!Gorunum.Onay("Satış silinsin mi? Satılan adet stoğa geri eklenecek.")) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    var h = db.TBLURUNHAREKET.Find(seciliId.Value);
                    var u = db.TBLURUN.Find(h.URUN);
                    if (u != null) u.STOK = (short)((u.STOK ?? 0) + (h.ADET ?? 0));   // stoğu iade et
                    db.TBLURUNHAREKET.Remove(h);
                    db.SaveChanges();
                }
                LookuplariDoldur();
                Listele();
                Temizle();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnTemizle_Click(object sender, EventArgs e) { Temizle(); }

        private void Temizle()
        {
            seciliId = null;
            lkpUrun.EditValue = lkpCari.EditValue = lkpPersonel.EditValue = null;
            spinAdet.Value = 1;
            calcBirimFiyat.Value = 0;
            txtSeriNo.Text = string.Empty;
            dateTarih.EditValue = DateTime.Today;
        }

        /// <summary>Seçili satıştan fatura üretir: TBLFATURABILGI (başlık) + TBLFATURADETAY (kalem).</summary>
        private void BtnFatura_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir satış seçin."); return; }
            try
            {
                string faturaNo;
                using (var db = new DbTeknikServisEntities())
                {
                    var h = db.TBLURUNHAREKET.Find(seciliId.Value);
                    var c = db.TBLCARI.Find(h.MUSTERI);
                    string sonSira = db.TBLFATURABILGI.Where(f => f.SERI == "A").OrderByDescending(f => f.SIRANO).Select(f => f.SIRANO).FirstOrDefault();
                    int sira = 1; int.TryParse(sonSira, out sira); sira = string.IsNullOrEmpty(sonSira) ? 1 : sira + 1;
                    var fatura = new TBLFATURABILGI
                    {
                        SERI = "A", SIRANO = sira.ToString("000000"), TARIH = DateTime.Today, SAAT = DateTime.Now.ToString("HH:mm"),
                        VERGIDAIRE = c?.VERGIDAIRESI, CARI = h.MUSTERI, PERSONEL = h.PERSONEL
                    };
                    db.TBLFATURABILGI.Add(fatura);
                    db.SaveChanges();
                    var u = db.TBLURUN.Find(h.URUN);
                    db.TBLFATURADETAY.Add(new TBLFATURADETAY
                    {
                        FATURAID = fatura.ID, URUN = u?.AD, ADET = h.ADET,
                        FIYAT = (h.ADET ?? 0) > 0 ? h.FIYAT / h.ADET : h.FIYAT, TUTAR = h.FIYAT
                    });
                    db.SaveChanges();
                    faturaNo = fatura.SERI + "-" + fatura.SIRANO;
                }
                Gorunum.Bilgi("Fatura oluşturuldu (" + faturaNo + "). Faturalar ekranından görüntüleyebilirsiniz.");
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }
    }
}
