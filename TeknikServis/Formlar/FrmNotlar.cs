using System;
using System.Linq;
using DevExpress.XtraEditors;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>Kişisel notlar / yapılacaklar listesi.</summary>
    public partial class FrmNotlar : XtraForm
    {
        private int? seciliId;

        public FrmNotlar()
        {
            InitializeComponent();
        }

        private void FrmNotlar_Load(object sender, EventArgs e)
        {
            Gorunum.GridAyarla(gridView);
            // Kart görünümü: yapışkan not kartları (tamamlananlar soluk)
            var kart = new KartGorunumu(gridControl, gridView, "ID",
                "<div class='not'><div class='notbaslik'>${BASLIK}</div><div class='notmetin'>${ICERIK}</div>" +
                "<div class='durum'><span class='yesil-yazi'>${BITTI}</span></div></div>",
                null, new System.Drawing.Size(260, 150), r =>
                {
                    r["BITTI"] = r["DURUM"] != DBNull.Value && Convert.ToBoolean(r["DURUM"]) ? "✓ Tamamlandı" : "";
                }, "BITTI");
            kart.BaslikSaginaYerlestir(lblBaslik);
            kart.Goster(true);
            // Zaten seçili satıra tekrar tıklanınca da bilgileri yükle
            gridView.RowClick += (s, ev) => GridView_FocusedRowChanged(s, null);
            Listele();
        }

        private void Listele()
        {
            using (var db = new DbTeknikServisEntities())
            {
                gridControl.DataSource = db.TBLNOTLARIM.OrderBy(n => n.DURUM).ThenByDescending(n => n.ID)
                    .Select(n => new { n.ID, n.BASLIK, n.ICERIK, n.DURUM }).ToList();
            }
            Gorunum.Basliklar(gridView, "ID", "No", "BASLIK", "Başlık", "ICERIK", "İçerik", "DURUM", "Tamamlandı");
        }

        private void GridView_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            object id = gridView.GetFocusedRowCellValue("ID");
            if (id == null) return;
            seciliId = Convert.ToInt32(id);
            txtBaslik.Text = Convert.ToString(gridView.GetFocusedRowCellValue("BASLIK"));
            memoIcerik.Text = Convert.ToString(gridView.GetFocusedRowCellValue("ICERIK"));
            chkDurum.Checked = Convert.ToBoolean(gridView.GetFocusedRowCellValue("DURUM") ?? false);
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text)) { Gorunum.Uyari("Başlık boş olamaz."); return; }
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLNOTLARIM.Add(new TBLNOTLARIM { BASLIK = txtBaslik.Text.Trim(), ICERIK = memoIcerik.Text.Trim(), DURUM = chkDurum.Checked });
                    db.SaveChanges();
                }
                Listele();
                Temizle();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir not seçin."); return; }
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    var n = db.TBLNOTLARIM.Find(seciliId.Value);
                    n.BASLIK = txtBaslik.Text.Trim();
                    n.ICERIK = memoIcerik.Text.Trim();
                    n.DURUM = chkDurum.Checked;
                    db.SaveChanges();
                }
                Listele();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir not seçin."); return; }
            if (!Gorunum.Onay("Not silinsin mi?")) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLNOTLARIM.Remove(db.TBLNOTLARIM.Find(seciliId.Value));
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
            txtBaslik.Text = memoIcerik.Text = string.Empty;
            chkDurum.Checked = false;
            txtBaslik.Focus();
        }
    }
}
