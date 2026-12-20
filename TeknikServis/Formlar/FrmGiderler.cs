using System;
using System.Linq;
using DevExpress.XtraEditors;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>İşletme giderleri (kira, fatura, parça alımı...). Başlıkta toplam gider gösterilir.</summary>
    public partial class FrmGiderler : XtraForm
    {
        private int? seciliId;

        public FrmGiderler()
        {
            InitializeComponent();
        }

        private void FrmGiderler_Load(object sender, EventArgs e)
        {
            Gorunum.GridAyarla(gridView);
            gridView.RowClick += (s, ev) => GridView_FocusedRowChanged(s, null);
            Listele();
            Temizle();
        }

        private void Listele()
        {
            using (var db = new DbTeknikServisEntities())
            {
                gridControl.DataSource = db.TBLGIDER.OrderByDescending(g => g.TARIH)
                    .Select(g => new { g.GIDERID, g.GIDERACIKLAMA, g.TARIH, g.TUTAR }).ToList();
                decimal toplam = db.TBLGIDER.Sum(g => (decimal?)g.TUTAR) ?? 0;
                DateTime ayBasi = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                decimal buAy = db.TBLGIDER.Where(g => g.TARIH >= ayBasi).Sum(g => (decimal?)g.TUTAR) ?? 0;
                lblBaslik.Text = "Giderler      Toplam: " + toplam.ToString("c2") + "      Bu ay: " + buAy.ToString("c2");
            }
            Gorunum.Basliklar(gridView, "GIDERID", "No", "GIDERACIKLAMA", "Açıklama", "TARIH", "Tarih", "TUTAR", "Tutar");
            Gorunum.ParaKolonu(gridView, "TUTAR");
        }

        private void GridView_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            object id = gridView.GetFocusedRowCellValue("GIDERID");
            if (id == null) return;
            seciliId = Convert.ToInt32(id);
            txtAciklama.Text = Convert.ToString(gridView.GetFocusedRowCellValue("GIDERACIKLAMA"));
            dateTarih.EditValue = gridView.GetFocusedRowCellValue("TARIH");
            calcTutar.Value = Convert.ToDecimal(gridView.GetFocusedRowCellValue("TUTAR") ?? 0m);
        }

        private bool Gecerli()
        {
            if (string.IsNullOrWhiteSpace(txtAciklama.Text)) { Gorunum.Uyari("Açıklama boş olamaz."); return false; }
            if (calcTutar.Value <= 0) { Gorunum.Uyari("Tutar sıfırdan büyük olmalı."); return false; }
            return true;
        }

        private void FormdanAktar(TBLGIDER g)
        {
            g.GIDERACIKLAMA = txtAciklama.Text.Trim();
            g.TARIH = dateTarih.EditValue as DateTime? ?? DateTime.Today;
            g.TUTAR = calcTutar.Value;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (!Gecerli()) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    var g = new TBLGIDER();
                    FormdanAktar(g);
                    db.TBLGIDER.Add(g);
                    db.SaveChanges();
                }
                Listele();
                Temizle();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir gider seçin."); return; }
            if (!Gecerli()) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    FormdanAktar(db.TBLGIDER.Find(seciliId.Value));
                    db.SaveChanges();
                }
                Listele();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir gider seçin."); return; }
            if (!Gorunum.Onay("Gider kaydı silinsin mi?")) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLGIDER.Remove(db.TBLGIDER.Find(seciliId.Value));
                    db.SaveChanges();
                }
                Listele();
                Temizle();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnTemizle_Click(object sender, EventArgs e) { Temizle(); }

        private void Temizle()
        {
            seciliId = null;
            txtAciklama.Text = string.Empty;
            dateTarih.EditValue = DateTime.Today;
            calcTutar.Value = 0;
            txtAciklama.Focus();
        }
    }
}
