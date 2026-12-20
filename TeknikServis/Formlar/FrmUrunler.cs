using System;
using System.Drawing;
using System.Linq;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>Ürün listesi ve ürün ekleme / güncelleme / silme (Entity Framework + LINQ).</summary>
    public partial class FrmUrunler : XtraForm
    {
        private int? seciliId;
        public const int KritikStok = 5;

        public FrmUrunler()
        {
            InitializeComponent();
        }

        private void FrmUrunler_Load(object sender, EventArgs e)
        {
            Gorunum.GridAyarla(gridView);
            // Kart görünümü: ürün kartları, stok durumuna göre renkli rozet
            var kart = new KartGorunumu(gridControl, gridView, "ID",
                "<div class='kart'><div class='govde'><div class='ust'>${UST}</div>" +
                "<div class='baslik'>${AD}</div><div class='fiyat'>${FIYATYAZI}</div>" +
                "<div class='durum'><span class='yesil-yazi'>${STOKIYI}</span><span class='amber-yazi'>${STOKKRITIK}</span><span class='kirmizi-yazi'>${STOKYOK}</span></div></div></div>",
                null, new System.Drawing.Size(270, 140), r =>
                {
                    int stok = r["STOK"] == DBNull.Value ? 0 : Convert.ToInt32(r["STOK"]);
                    decimal fiyat = r["SATISFIYAT"] == DBNull.Value ? 0 : Convert.ToDecimal(r["SATISFIYAT"]);
                    r["UST"] = KartGorunumu.Birlestir(KartGorunumu.M(r, "MARKA"), KartGorunumu.M(r, "KATEGORI"));
                    r["FIYATYAZI"] = fiyat.ToString("c0");
                    // Stok durumu üç ayrı alana yazılır; sadece biri dolu olur ve kendi rengiyle görünür
                    r["STOKIYI"] = stok > KritikStok ? "● Stokta: " + stok + " adet" : "";
                    r["STOKKRITIK"] = stok > 0 && stok <= KritikStok ? "● Kritik stok: " + stok + " adet" : "";
                    r["STOKYOK"] = stok <= 0 ? "● Tükendi" : "";
                }, "UST", "FIYATYAZI", "STOKIYI", "STOKKRITIK", "STOKYOK");
            kart.BaslikSaginaYerlestir(lblBaslik);
            kart.Goster(true);
            // Zaten seçili satıra tekrar tıklanınca da bilgileri yükle
            gridView.RowClick += (s, ev) => GridView_FocusedRowChanged(s, null);
            gridView.RowCellStyle += GridView_RowCellStyle;
            KategorileriYukle();
            Listele();
        }

        private void KategorileriYukle()
        {
            using (var db = new DbTeknikServisEntities())
            {
                lkpKategori.Properties.DataSource = db.TBLKATEGORI.OrderBy(k => k.AD)
                    .Select(k => new { k.ID, k.AD }).ToList();
            }
            lkpKategori.Properties.DisplayMember = "AD";
            lkpKategori.Properties.ValueMember = "ID";
            lkpKategori.Properties.Columns.Clear();
            lkpKategori.Properties.Columns.Add(new LookUpColumnInfo("AD", "Kategori"));
        }

        public void Listele()
        {
            using (var db = new DbTeknikServisEntities())
            {
                // LINQ sorgusu: ürünleri kategori adıyla birlikte getir
                gridControl.DataSource = (from u in db.TBLURUN
                                          orderby u.ID descending
                                          select new
                                          {
                                              u.ID,
                                              u.AD,
                                              u.MARKA,
                                              KATEGORI = u.TBLKATEGORI.AD,
                                              u.ALISFIYAT,
                                              u.SATISFIYAT,
                                              u.STOK,
                                              u.DURUM
                                          }).ToList();
            }
            Gorunum.Basliklar(gridView, "ID", "No", "AD", "Ürün Adı", "MARKA", "Marka", "KATEGORI", "Kategori",
                "ALISFIYAT", "Alış Fiyatı", "SATISFIYAT", "Satış Fiyatı", "STOK", "Stok", "DURUM", "Satışta");
            Gorunum.ParaKolonu(gridView, "ALISFIYAT", "SATISFIYAT");
        }

        // Kritik stoktaki ürünleri kırmızı göster
        private void GridView_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName != "STOK") return;
            object deger = gridView.GetRowCellValue(e.RowHandle, "STOK");
            if (deger != null && Convert.ToInt32(deger) <= KritikStok)
            {
                e.Appearance.BackColor = Color.FromArgb(255, 220, 220);
                e.Appearance.ForeColor = Color.DarkRed;
                e.Appearance.FontStyleDelta = FontStyle.Bold;
            }
        }

        private void GridView_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            object id = gridView.GetFocusedRowCellValue("ID");
            if (id == null) return;
            seciliId = Convert.ToInt32(id);
            using (var db = new DbTeknikServisEntities())
            {
                var u = db.TBLURUN.Find(seciliId.Value);
                if (u == null) return;
                txtAd.Text = u.AD;
                txtMarka.Text = u.MARKA;
                lkpKategori.EditValue = u.KATEGORI;
                calcAlis.Value = u.ALISFIYAT ?? 0;
                calcSatis.Value = u.SATISFIYAT ?? 0;
                spinStok.Value = u.STOK ?? 0;
                chkDurum.Checked = u.DURUM ?? false;
            }
        }

        private bool Gecerli()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text)) { Gorunum.Uyari("Ürün adı boş olamaz."); return false; }
            if (lkpKategori.EditValue == null) { Gorunum.Uyari("Lütfen bir kategori seçin."); return false; }
            if (calcSatis.Value < calcAlis.Value && !Gorunum.Onay("Satış fiyatı alış fiyatından düşük. Yine de kaydedilsin mi?")) return false;
            return true;
        }

        private void FormdanAktar(TBLURUN u)
        {
            u.AD = txtAd.Text.Trim();
            u.MARKA = txtMarka.Text.Trim();
            u.KATEGORI = Convert.ToByte(lkpKategori.EditValue);
            u.ALISFIYAT = calcAlis.Value;
            u.SATISFIYAT = calcSatis.Value;
            u.STOK = Convert.ToInt16(spinStok.Value);
            u.DURUM = chkDurum.Checked;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (!Gecerli()) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    var u = new TBLURUN();
                    FormdanAktar(u);
                    db.TBLURUN.Add(u);
                    db.SaveChanges();
                }
                Gorunum.Bilgi("Ürün kaydedildi.");
                Listele();
                Temizle();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir ürün seçin."); return; }
            if (!Gecerli()) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    var u = db.TBLURUN.Find(seciliId.Value);
                    FormdanAktar(u);
                    db.SaveChanges();
                }
                Gorunum.Bilgi("Ürün güncellendi.");
                Listele();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir ürün seçin."); return; }
            if (!Gorunum.Onay("\"" + txtAd.Text + "\" silinsin mi?")) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLURUN.Remove(db.TBLURUN.Find(seciliId.Value));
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

        /// <summary>Yeni kayıt için alanları boşaltır (Ribbon'daki "Yeni Ürün" de bunu çağırır).</summary>
        public void Temizle()
        {
            seciliId = null;
            txtAd.Text = txtMarka.Text = string.Empty;
            lkpKategori.EditValue = null;
            calcAlis.Value = calcSatis.Value = 0;
            spinStok.Value = 0;
            chkDurum.Checked = true;
            txtAd.Focus();
        }
    }
}
