using System;
using System.Linq;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>Cari (müşteri) işlemleri. İl listesi TBLILLER tablosundan gelir.</summary>
    public partial class FrmCariler : XtraForm
    {
        private int? seciliId;

        public FrmCariler()
        {
            InitializeComponent();
        }

        private void FrmCariler_Load(object sender, EventArgs e)
        {
            Gorunum.GridAyarla(gridView);
            // Kart görünümü: müşteriler kişi kartı olarak (tablo da düğmeyle açılabilir)
            var kart = new KartGorunumu(gridControl, gridView, "ID",
                "<div class='kart'><div class='avatar'>${BASHARF}</div><div class='govde'>" +
                "<div class='baslik'>${TAMAD}</div><div class='satir'>${TELEFON}</div>" +
                "<div class='satir soluk'>${MAIL}</div><div class='ust'>${KONUM}</div></div></div>",
                null, new System.Drawing.Size(300, 112), r =>
                {
                    string ad = KartGorunumu.M(r, "AD"), soyad = KartGorunumu.M(r, "SOYAD");
                    r["BASHARF"] = KartGorunumu.BasHarf(ad, soyad);
                    r["TAMAD"] = ad + " " + soyad;
                    r["KONUM"] = KartGorunumu.Birlestir(KartGorunumu.M(r, "IL") + (KartGorunumu.M(r, "ILCE").Length > 0 ? " / " + KartGorunumu.M(r, "ILCE") : ""), KartGorunumu.M(r, "STATU"));
                }, "BASHARF", "TAMAD", "KONUM");
            kart.BaslikSaginaYerlestir(lblBaslik);
            kart.Goster(true);
            // Zaten seçili satıra tekrar tıklanınca da bilgileri yükle
            gridView.RowClick += (s, ev) => GridView_FocusedRowChanged(s, null);
            cmbStatu.Properties.Items.AddRange(new object[] { "Bireysel", "Kurumsal" });
            using (var db = new DbTeknikServisEntities())
            {
                lkpIl.Properties.DataSource = db.TBLILLER.OrderBy(i => i.ID).Select(i => new { i.AD }).ToList();
            }
            lkpIl.Properties.DisplayMember = "AD";
            lkpIl.Properties.ValueMember = "AD";
            lkpIl.Properties.Columns.Clear();
            lkpIl.Properties.Columns.Add(new LookUpColumnInfo("AD", "İl"));
            Listele();
        }

        private void Listele()
        {
            using (var db = new DbTeknikServisEntities())
            {
                gridControl.DataSource = db.TBLCARI.OrderBy(c => c.AD)
                    .Select(c => new { c.ID, c.AD, c.SOYAD, c.TELEFON, c.MAIL, c.IL, c.ILCE, c.STATU }).ToList();
            }
            Gorunum.Basliklar(gridView, "ID", "No", "AD", "Ad", "SOYAD", "Soyad", "TELEFON", "Telefon", "MAIL", "E-posta",
                "IL", "İl", "ILCE", "İlçe", "STATU", "Statü");
        }

        private void GridView_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            object id = gridView.GetFocusedRowCellValue("ID");
            if (id == null) return;
            seciliId = Convert.ToInt32(id);
            using (var db = new DbTeknikServisEntities())
            {
                var c = db.TBLCARI.Find(seciliId.Value);
                if (c == null) return;
                txtAd.Text = c.AD; txtSoyad.Text = c.SOYAD; txtTelefon.Text = c.TELEFON; txtMail.Text = c.MAIL;
                lkpIl.EditValue = c.IL; txtIlce.Text = c.ILCE; cmbStatu.EditValue = c.STATU;
                txtBanka.Text = c.BANKA; txtVergiDairesi.Text = c.VERGIDAIRESI; txtVergiNo.Text = c.VERGINO;
                memoAdres.Text = c.ADRES;
            }
        }

        private bool Gecerli()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            { Gorunum.Uyari("Ad ve soyad boş olamaz."); return false; }
            if (txtMail.Text.Trim().Length > 0 && !txtMail.Text.Contains("@"))
            { Gorunum.Uyari("E-posta adresi geçersiz."); return false; }
            return true;
        }

        private void FormdanAktar(TBLCARI c)
        {
            c.AD = txtAd.Text.Trim(); c.SOYAD = txtSoyad.Text.Trim(); c.TELEFON = txtTelefon.Text.Trim();
            c.MAIL = txtMail.Text.Trim(); c.IL = lkpIl.EditValue as string; c.ILCE = txtIlce.Text.Trim();
            c.STATU = cmbStatu.EditValue as string; c.BANKA = txtBanka.Text.Trim();
            c.VERGIDAIRESI = txtVergiDairesi.Text.Trim(); c.VERGINO = txtVergiNo.Text.Trim(); c.ADRES = memoAdres.Text.Trim();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (!Gecerli()) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    var c = new TBLCARI();
                    FormdanAktar(c);
                    db.TBLCARI.Add(c);
                    db.SaveChanges();
                }
                Gorunum.Bilgi("Cari kaydedildi.");
                Listele();
                Temizle();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir cari seçin."); return; }
            if (!Gecerli()) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    FormdanAktar(db.TBLCARI.Find(seciliId.Value));
                    db.SaveChanges();
                }
                Gorunum.Bilgi("Cari güncellendi.");
                Listele();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir cari seçin."); return; }
            if (!Gorunum.Onay("\"" + txtAd.Text + " " + txtSoyad.Text + "\" silinsin mi?")) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLCARI.Remove(db.TBLCARI.Find(seciliId.Value));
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
            foreach (var t in new TextEdit[] { txtAd, txtSoyad, txtTelefon, txtMail, txtIlce, txtBanka, txtVergiDairesi, txtVergiNo, memoAdres })
                t.Text = string.Empty;
            lkpIl.EditValue = null;
            cmbStatu.EditValue = null;
            txtAd.Focus();
        }
    }
}
