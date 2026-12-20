using System;
using System.Linq;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>Personel işlemleri. Departman seçimi LookUpEdit ile yapılır.</summary>
    public partial class FrmPersoneller : XtraForm
    {
        private short? seciliId;

        public FrmPersoneller()
        {
            InitializeComponent();
        }

        private void FrmPersoneller_Load(object sender, EventArgs e)
        {
            Gorunum.GridAyarla(gridView);
            // Kart görünümü: personel kartları
            var kart = new KartGorunumu(gridControl, gridView, "ID",
                "<div class='kart'><div class='avatar'>${BASHARF}</div><div class='govde'>" +
                "<div class='baslik'>${TAMAD}</div><div><span class='rozet mor'>${DEPARTMAN}</span></div>" +
                "<div class='satir'>${TELEFON}</div><div class='satir soluk'>${MAIL}</div></div></div>",
                null, new System.Drawing.Size(300, 126), r =>
                {
                    string ad = KartGorunumu.M(r, "AD"), soyad = KartGorunumu.M(r, "SOYAD");
                    r["BASHARF"] = KartGorunumu.BasHarf(ad, soyad);
                    r["TAMAD"] = ad + " " + soyad;
                }, "BASHARF", "TAMAD");
            kart.BaslikSaginaYerlestir(lblBaslik);
            kart.Goster(true);
            // Zaten seçili satıra tekrar tıklanınca da bilgileri yükle
            gridView.RowClick += (s, ev) => GridView_FocusedRowChanged(s, null);
            using (var db = new DbTeknikServisEntities())
            {
                lkpDepartman.Properties.DataSource = db.TBLDEPARTMAN.OrderBy(d => d.AD).Select(d => new { d.ID, d.AD }).ToList();
            }
            lkpDepartman.Properties.DisplayMember = "AD";
            lkpDepartman.Properties.ValueMember = "ID";
            lkpDepartman.Properties.Columns.Clear();
            lkpDepartman.Properties.Columns.Add(new LookUpColumnInfo("AD", "Departman"));
            Listele();
        }

        private void Listele()
        {
            using (var db = new DbTeknikServisEntities())
            {
                gridControl.DataSource = (from p in db.TBLPERSONEL
                                          orderby p.AD
                                          select new { p.ID, p.AD, p.SOYAD, DEPARTMAN = p.TBLDEPARTMAN.AD, p.MAIL, p.TELEFON }).ToList();
            }
            Gorunum.Basliklar(gridView, "ID", "No", "AD", "Ad", "SOYAD", "Soyad", "DEPARTMAN", "Departman", "MAIL", "E-posta", "TELEFON", "Telefon");
        }

        private void GridView_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            object id = gridView.GetFocusedRowCellValue("ID");
            if (id == null) return;
            seciliId = Convert.ToInt16(id);
            using (var db = new DbTeknikServisEntities())
            {
                var p = db.TBLPERSONEL.Find(seciliId.Value);
                if (p == null) return;
                txtAd.Text = p.AD; txtSoyad.Text = p.SOYAD; lkpDepartman.EditValue = p.DEPARTMAN;
                txtMail.Text = p.MAIL; txtTelefon.Text = p.TELEFON;
            }
        }

        private bool Gecerli()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            { Gorunum.Uyari("Ad ve soyad boş olamaz."); return false; }
            if (lkpDepartman.EditValue == null) { Gorunum.Uyari("Lütfen bir departman seçin."); return false; }
            return true;
        }

        private void FormdanAktar(TBLPERSONEL p)
        {
            p.AD = txtAd.Text.Trim(); p.SOYAD = txtSoyad.Text.Trim();
            p.DEPARTMAN = Convert.ToByte(lkpDepartman.EditValue);
            p.MAIL = txtMail.Text.Trim(); p.TELEFON = txtTelefon.Text.Trim();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (!Gecerli()) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    var p = new TBLPERSONEL();
                    FormdanAktar(p);
                    db.TBLPERSONEL.Add(p);
                    db.SaveChanges();
                }
                Listele();
                Temizle();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir personel seçin."); return; }
            if (!Gecerli()) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    FormdanAktar(db.TBLPERSONEL.Find(seciliId.Value));
                    db.SaveChanges();
                }
                Listele();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir personel seçin."); return; }
            if (!Gorunum.Onay("\"" + txtAd.Text + " " + txtSoyad.Text + "\" silinsin mi?")) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLPERSONEL.Remove(db.TBLPERSONEL.Find(seciliId.Value));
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
            txtAd.Text = txtSoyad.Text = txtMail.Text = txtTelefon.Text = string.Empty;
            lkpDepartman.EditValue = null;
            txtAd.Focus();
        }
    }
}
