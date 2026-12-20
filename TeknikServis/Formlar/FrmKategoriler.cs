using System;
using System.Linq;
using DevExpress.XtraEditors;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>Kategori ekleme / güncelleme / silme. Listede her kategorideki ürün sayısı da görünür.</summary>
    public partial class FrmKategoriler : XtraForm
    {
        private byte? seciliId;

        public FrmKategoriler()
        {
            InitializeComponent();
        }

        private void FrmKategoriler_Load(object sender, EventArgs e)
        {
            Gorunum.GridAyarla(gridView);
            // Zaten seçili satıra tekrar tıklanınca da bilgileri yükle
            gridView.RowClick += (s, ev) => GridView_FocusedRowChanged(s, null);
            Listele();
        }

        private void Listele()
        {
            using (var db = new DbTeknikServisEntities())
            {
                gridControl.DataSource = db.TBLKATEGORI
                    .Select(k => new { k.ID, k.AD, URUNSAYISI = k.TBLURUN.Count() })
                    .OrderBy(k => k.AD).ToList();
            }
            Gorunum.Basliklar(gridView, "ID", "No", "AD", "Kategori", "URUNSAYISI", "Ürün Sayısı");
        }

        private void GridView_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            object id = gridView.GetFocusedRowCellValue("ID");
            if (id == null) return;
            seciliId = Convert.ToByte(id);
            txtAd.Text = Convert.ToString(gridView.GetFocusedRowCellValue("AD"));
        }

        private bool Gecerli()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text)) { Gorunum.Uyari("Kategori adı boş olamaz."); return false; }
            return true;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (!Gecerli()) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    string ad = txtAd.Text.Trim();
                    if (db.TBLKATEGORI.Any(k => k.AD == ad)) { Gorunum.Uyari("Bu kategori zaten var."); return; }
                    db.TBLKATEGORI.Add(new TBLKATEGORI { AD = ad });
                    db.SaveChanges();
                }
                Listele();
                Temizle();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir kategori seçin."); return; }
            if (!Gecerli()) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLKATEGORI.Find(seciliId.Value).AD = txtAd.Text.Trim();
                    db.SaveChanges();
                }
                Listele();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir kategori seçin."); return; }
            if (!Gorunum.Onay("\"" + txtAd.Text + "\" kategorisi silinsin mi?")) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLKATEGORI.Remove(db.TBLKATEGORI.Find(seciliId.Value));
                    db.SaveChanges();
                }
                Listele();
                Temizle();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            seciliId = null;
            txtAd.Text = string.Empty;
            txtAd.Focus();
        }
    }
}
