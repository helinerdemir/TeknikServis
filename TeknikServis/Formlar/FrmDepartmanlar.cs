using System;
using System.Linq;
using DevExpress.XtraEditors;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>Departman işlemleri. Listede her departmandaki personel sayısı görünür.</summary>
    public partial class FrmDepartmanlar : XtraForm
    {
        private byte? seciliId;

        public FrmDepartmanlar()
        {
            InitializeComponent();
        }

        private void FrmDepartmanlar_Load(object sender, EventArgs e)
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
                gridControl.DataSource = db.TBLDEPARTMAN
                    .Select(d => new { d.ID, d.AD, d.ACIKLAMA, PERSONELSAYISI = d.TBLPERSONEL.Count() })
                    .OrderBy(d => d.AD).ToList();
            }
            Gorunum.Basliklar(gridView, "ID", "No", "AD", "Departman", "ACIKLAMA", "Açıklama", "PERSONELSAYISI", "Personel Sayısı");
        }

        private void GridView_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            object id = gridView.GetFocusedRowCellValue("ID");
            if (id == null) return;
            seciliId = Convert.ToByte(id);
            txtAd.Text = Convert.ToString(gridView.GetFocusedRowCellValue("AD"));
            memoAciklama.Text = Convert.ToString(gridView.GetFocusedRowCellValue("ACIKLAMA"));
        }

        private bool Gecerli()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text)) { Gorunum.Uyari("Departman adı boş olamaz."); return false; }
            return true;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (!Gecerli()) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLDEPARTMAN.Add(new TBLDEPARTMAN { AD = txtAd.Text.Trim(), ACIKLAMA = memoAciklama.Text.Trim() });
                    db.SaveChanges();
                }
                Listele();
                Temizle();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir departman seçin."); return; }
            if (!Gecerli()) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    var d = db.TBLDEPARTMAN.Find(seciliId.Value);
                    d.AD = txtAd.Text.Trim();
                    d.ACIKLAMA = memoAciklama.Text.Trim();
                    db.SaveChanges();
                }
                Listele();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir departman seçin."); return; }
            if (!Gorunum.Onay("\"" + txtAd.Text + "\" departmanı silinsin mi?")) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLDEPARTMAN.Remove(db.TBLDEPARTMAN.Find(seciliId.Value));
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
            txtAd.Text = memoAciklama.Text = string.Empty;
            txtAd.Focus();
        }
    }
}
