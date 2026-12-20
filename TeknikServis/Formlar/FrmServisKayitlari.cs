using System;
using System.Drawing;
using System.Linq;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Arızalı ürün kabul ve servis takibi. Durum değişince veritabanındaki
    /// TRG_URUNKABUL_TAKIP tetikleyicisi takip geçmişine otomatik satır ekler.
    /// </summary>
    public partial class FrmServisKayitlari : XtraForm
    {
        public static readonly string[] Durumlar =
            { "Kabul Edildi", "Arıza Tespiti", "Tamirde", "Parça Bekliyor", "Tamamlandı", "Teslim Edildi", "İade" };

        private int? seciliId;

        public FrmServisKayitlari()
        {
            InitializeComponent();
        }

        private void FrmServisKayitlari_Load(object sender, EventArgs e)
        {
            Gorunum.GridAyarla(gridView);
            gridView.RowClick += (s, ev) => GridView_FocusedRowChanged(s, null);
            gridView.RowStyle += GridView_RowStyle;
            gridView.DoubleClick += (s, ev) => BtnDetay_Click(s, ev);
            cmbDurum.Properties.Items.AddRange(Durumlar);

            LookuplariYukle();
            YeniEklemeAyarla(lkpCari, true);
            YeniEklemeAyarla(lkpUrun, false);
            Listele();
            Temizle();
        }

        private void LookuplariYukle()
        {
            using (var db = new DbTeknikServisEntities())
            {
                LookupDoldur(lkpUrun, db.TBLURUN.OrderBy(u => u.AD).Select(u => new { u.ID, AD = u.AD + " (" + u.MARKA + ")" }).ToList(), "Ürün");
                LookupDoldur(lkpCari, db.TBLCARI.OrderBy(c => c.AD).Select(c => new { c.ID, AD = c.AD + " " + c.SOYAD }).ToList(), "Müşteri");
                LookupDoldur(lkpPersonel, db.TBLPERSONEL.OrderBy(p => p.AD).Select(p => new { p.ID, AD = p.AD + " " + p.SOYAD }).ToList(), "Teknisyen");
            }
        }

        /// <summary>
        /// Listede olmayan müşteri/ürün için: kutunun yanındaki "+" düğmesi veya listede olmayan bir isim yazılması
        /// hızlı ekleme penceresini açar; yeni kayıt tabloya eklenir ve kutuda seçili olur.
        /// </summary>
        private void YeniEklemeAyarla(LookUpEdit lkp, bool musteri)
        {
            var arti = new EditorButton(ButtonPredefines.Plus) { ToolTip = musteri ? "Yeni müşteri ekle" : "Yeni ürün / cihaz ekle" };
            lkp.Properties.Buttons.Add(arti);
            lkp.Properties.TextEditStyle = TextEditStyles.Standard;
            lkp.Properties.SearchMode = SearchMode.AutoComplete;
            lkp.Properties.NullValuePrompt = musteri ? "Seçin veya yeni isim yazın" : "Seçin veya yeni cihaz yazın";
            lkp.ButtonClick += (s, e) =>
            {
                if (e.Button.Kind == ButtonPredefines.Plus) YeniEkle(lkp, musteri, null);
            };
            lkp.ProcessNewValue += (s, e) =>
            {
                string metin = Convert.ToString(e.DisplayValue).Trim();
                if (metin.Length == 0) return;
                e.Handled = true;
                BeginInvoke(new Action(() =>
                {
                    if (Gorunum.Onay("'" + metin + "' " + (musteri ? "müşteri" : "ürün") + " listesinde yok.\n\nYeni " + (musteri ? "müşteri" : "ürün") + " olarak eklensin mi?"))
                        YeniEkle(lkp, musteri, metin);
                    else
                        lkp.EditValue = null;
                }));
            };
        }

        private void YeniEkle(LookUpEdit lkp, bool musteri, string onDeger)
        {
            int? id = musteri ? FrmHizliEkle.Musteri(this, onDeger) : FrmHizliEkle.Urun(this, onDeger);
            if (id == null) return;
            object cari = lkpCari.EditValue, urun = lkpUrun.EditValue, personel = lkpPersonel.EditValue;
            LookuplariYukle();
            lkpCari.EditValue = musteri ? id : cari;
            lkpUrun.EditValue = musteri ? urun : id;
            lkpPersonel.EditValue = personel;
        }

        private static void LookupDoldur(LookUpEdit lkp, object kaynak, string baslik)
        {
            lkp.Properties.DataSource = kaynak;
            lkp.Properties.DisplayMember = "AD";
            lkp.Properties.ValueMember = "ID";
            lkp.Properties.Columns.Clear();
            lkp.Properties.Columns.Add(new LookUpColumnInfo("AD", baslik));
        }

        public void Listele()
        {
            using (var db = new DbTeknikServisEntities())
            {
                gridControl.DataSource = (from k in db.TBLURUNKABUL
                                          orderby k.ISLEMID descending
                                          select new
                                          {
                                              k.ISLEMID,
                                              k.SERINO,
                                              URUN = k.TBLURUN.AD,
                                              k.TBLURUN.MARKA,
                                              MUSTERI = k.TBLCARI.AD + " " + k.TBLCARI.SOYAD,
                                              TEKNISYEN = k.TBLPERSONEL.AD + " " + k.TBLPERSONEL.SOYAD,
                                              k.GELISTARIH,
                                              k.CIKISTARIHI,
                                              k.DURUM,
                                              k.ARIZA
                                          }).ToList();
            }
            Gorunum.Basliklar(gridView, "ISLEMID", "İşlem No", "SERINO", "Seri No", "URUN", "Ürün", "MARKA", "Marka",
                "MUSTERI", "Müşteri", "TEKNISYEN", "Teknisyen", "GELISTARIH", "Geliş", "CIKISTARIHI", "Çıkış",
                "DURUM", "Durum", "ARIZA", "Arıza Açıklaması");
        }

        // Duruma göre satır rengi
        private void GridView_RowStyle(object sender, RowStyleEventArgs e)
        {
            if (e.RowHandle < 0) return;
            switch (Convert.ToString(gridView.GetRowCellValue(e.RowHandle, "DURUM")))
            {
                case "Parça Bekliyor": e.Appearance.BackColor = Color.FromArgb(255, 236, 200); break;
                case "Tamirde": e.Appearance.BackColor = Color.FromArgb(220, 235, 255); break;
                case "Tamamlandı": e.Appearance.BackColor = Color.FromArgb(215, 245, 220); break;
                case "Teslim Edildi": e.Appearance.ForeColor = Color.Gray; break;
            }
        }

        private void GridView_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            object id = gridView.GetFocusedRowCellValue("ISLEMID");
            if (id == null) return;
            seciliId = Convert.ToInt32(id);
            using (var db = new DbTeknikServisEntities())
            {
                var k = db.TBLURUNKABUL.Find(seciliId.Value);
                if (k == null) return;
                txtSeriNo.Text = k.SERINO;
                lkpUrun.EditValue = k.URUN;
                lkpCari.EditValue = k.CARI;
                lkpPersonel.EditValue = k.PERSONEL;
                dateGelis.EditValue = k.GELISTARIH;
                dateCikis.EditValue = k.CIKISTARIHI;
                cmbDurum.EditValue = k.DURUM;
                memoAriza.Text = k.ARIZA;
            }
        }

        private bool Gecerli()
        {
            if (string.IsNullOrWhiteSpace(txtSeriNo.Text)) { Gorunum.Uyari("Seri numarası boş olamaz."); return false; }
            if (lkpUrun.EditValue == null || lkpCari.EditValue == null || lkpPersonel.EditValue == null)
            { Gorunum.Uyari("Ürün, müşteri ve teknisyen seçilmelidir."); return false; }
            if (string.IsNullOrWhiteSpace(memoAriza.Text)) { Gorunum.Uyari("Arıza açıklaması boş olamaz."); return false; }
            return true;
        }

        private void FormdanAktar(TBLURUNKABUL k)
        {
            k.SERINO = txtSeriNo.Text.Trim().ToUpper();
            k.URUN = Convert.ToInt32(lkpUrun.EditValue);
            k.CARI = Convert.ToInt32(lkpCari.EditValue);
            k.PERSONEL = Convert.ToInt16(lkpPersonel.EditValue);
            k.GELISTARIH = dateGelis.EditValue as DateTime? ?? DateTime.Today;
            k.DURUM = cmbDurum.EditValue as string ?? "Kabul Edildi";
            k.ARIZA = memoAriza.Text.Trim();
            k.CIKISTARIHI = dateCikis.EditValue as DateTime?;
            // Teslim edilen ürünün çıkış tarihi boşsa bugünü yaz
            if (k.DURUM == "Teslim Edildi" && k.CIKISTARIHI == null)
                k.CIKISTARIHI = DateTime.Today;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (!Gecerli()) return;
            try
            {
                int yeniId;
                using (var db = new DbTeknikServisEntities())
                {
                    var k = new TBLURUNKABUL();
                    FormdanAktar(k);
                    db.TBLURUNKABUL.Add(k);
                    db.SaveChanges();
                    yeniId = k.ISLEMID;
                }
                Gorunum.Bilgi("Servis kaydı oluşturuldu. İşlem No: " + yeniId);
                Listele();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir servis kaydı seçin."); return; }
            if (!Gecerli()) return;
            try
            {
                string eskiDurum, yeniDurum;
                using (var db = new DbTeknikServisEntities())
                {
                    var k = db.TBLURUNKABUL.Find(seciliId.Value);
                    eskiDurum = k.DURUM;
                    FormdanAktar(k);
                    yeniDurum = k.DURUM;
                    db.SaveChanges();
                }
                Listele();
                // Durum değiştiyse müşteriyi bilgilendirme önerisi (mail ekranı şablonla açılır)
                if (eskiDurum != yeniDurum && ParentForm is FrmAnaForm ana
                    && Gorunum.Onay("Servis kaydı güncellendi. Durum '" + yeniDurum + "' oldu.\n\nMüşteriye e-posta ile bilgi gönderilsin mi?"))
                    ana.MusteriyeBildir(seciliId.Value, false);
                else if (eskiDurum == yeniDurum)
                    Gorunum.Bilgi("Servis kaydı güncellendi.");
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir servis kaydı seçin."); return; }
            if (!Gorunum.Onay("Servis kaydı ve tüm arıza/takip geçmişi silinsin mi?")) return;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    // İlişkili arıza detayları ve takip satırları veritabanında CASCADE ile silinir
                    db.TBLURUNKABUL.Remove(db.TBLURUNKABUL.Find(seciliId.Value));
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

        public void Temizle()
        {
            seciliId = null;
            txtSeriNo.Text = memoAriza.Text = string.Empty;
            lkpUrun.EditValue = lkpCari.EditValue = lkpPersonel.EditValue = null;
            dateGelis.EditValue = DateTime.Today;
            dateCikis.EditValue = null;
            cmbDurum.EditValue = "Kabul Edildi";
            txtSeriNo.Focus();
        }

        /// <summary>Üst çubuktaki aramadan gelir: tablodaki arama panelini doldurur.</summary>
        public void Ara(string metin)
        {
            gridView.ApplyFindFilter(metin);
        }

        private void BtnDetay_Click(object sender, EventArgs e)
        {
            if (seciliId == null) { Gorunum.Uyari("Önce listeden bir servis kaydı seçin."); return; }
            using (var frm = new FrmServisDetay(seciliId.Value))
                frm.ShowDialog(ParentForm ?? this);
            Listele();
        }

        private void BtnQr_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSeriNo.Text)) { Gorunum.Uyari("Önce bir servis kaydı seçin."); return; }
            using (var frm = new FrmQrKod(txtSeriNo.Text.Trim()))
                frm.ShowDialog(ParentForm ?? this);
        }
    }
}
