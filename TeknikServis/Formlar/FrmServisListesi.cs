using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using TeknikServis.Kontroller;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Servis Kayıtları (takip ekranı): kayıt girmek için değil, tüm servisleri izlemek ve yönetmek için.
    /// Durum filtreleri ve sayıları, bekleme süresi, gecikme vurgusu, hızlı durum güncelleme,
    /// müşteriye mail/SMS, QR kod ve Excel'e aktarma. Yeni kayıt "Yeni Servis Kaydı" ekranından girilir.
    /// </summary>
    public partial class FrmServisListesi : XtraForm
    {
        private const string Tumu = "Tümü", Devam = "Devam Eden", Geciken = "Geciken";
        private static readonly string[] Filtreler =
            { Tumu, Devam, Geciken, "Kabul Edildi", "Arıza Tespiti", "Tamirde", "Parça Bekliyor", "Tamamlandı", "Teslim Edildi" };

        private GridControl grid;
        private GridView view;
        private FlowLayoutPanel pnlFiltre;
        private readonly Dictionary<string, SimpleButton> filtreButonlari = new Dictionary<string, SimpleButton>();
        private DateEdit dateBas, dateBit;
        private ComboBoxEdit cmbYeniDurum;
        private LabelControl lblOzet;
        private string seciliFiltre = Tumu;
        private List<Satir> tumKayitlar = new List<Satir>();
        private KartGorunumu pano;

        public class Satir
        {
            public int ISLEMID { get; set; }
            public string SERVISNO { get; set; }
            public string SERINO { get; set; }
            public string URUN { get; set; }
            public string MARKA { get; set; }
            public string KATEGORI { get; set; }
            public string MUSTERI { get; set; }
            public string TELEFON { get; set; }
            public string TEKNISYEN { get; set; }
            public DateTime? GELIS { get; set; }
            public DateTime? CIKIS { get; set; }
            public int GUN { get; set; }
            public string DURUM { get; set; }
            public string ARIZA { get; set; }
            public decimal? UCRET { get; set; }
            public bool GECIKTI { get; set; }
        }

        public FrmServisListesi()
        {
            InitializeComponent();
            ArayuzOlustur();
        }

        private FrmAnaForm Ana => ParentForm as FrmAnaForm;

        private void ArayuzOlustur()
        {
            BackColor = Renk.Zemin;

            // ---- üst: başlık + filtreler + tarih
            var ust = new Panel { Dock = DockStyle.Top, Height = 112, BackColor = Renk.Zemin, Padding = new System.Windows.Forms.Padding(16, 10, 16, 6) };
            var baslik = new LabelControl { Location = new Point(16, 10), Text = "Servis Takibi" };
            baslik.Appearance.Font = new Font("Segoe UI Semibold", 15F);
            baslik.Appearance.ForeColor = Renk.Yazi;
            var alt = new LabelControl { Location = new Point(18, 42), Text = "Tüm servis kayıtlarını durumuna göre izleyin. Yeni kayıt için soldaki \"Yeni Servis Kaydı\"nı kullanın." };
            alt.Appearance.ForeColor = Renk.SoluYazi;
            pnlFiltre = new FlowLayoutPanel { Location = new Point(12, 68), WrapContents = true, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, BackColor = Renk.Zemin };
            foreach (string f in Filtreler)
            {
                var b = new SimpleButton { Text = f, Height = 32, AutoWidthInLayoutControl = false, Margin = new System.Windows.Forms.Padding(4, 2, 4, 2), Tag = f };
                b.Width = TextRenderer.MeasureText(f + " (00)", new Font("Segoe UI", 9.75F)).Width + 14;
                b.Click += (s, e) => { seciliFiltre = (string)((Control)s).Tag; Filtrele(); };
                filtreButonlari[f] = b;
                pnlFiltre.Controls.Add(b);
            }
            dateBas = new DateEdit { Width = 120, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            dateBit = new DateEdit { Width = 120, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            dateBas.EditValue = null; dateBit.EditValue = null;
            dateBas.Properties.AllowNullInput = dateBit.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            dateBas.Properties.NullValuePromptShowForEmptyValue = dateBit.Properties.NullValuePromptShowForEmptyValue = true;
            dateBas.Properties.NullValuePrompt = "Başlangıç";
            dateBit.Properties.NullValuePrompt = "Bitiş";
            dateBas.EditValueChanged += (s, e) => Filtrele();
            dateBit.EditValueChanged += (s, e) => Filtrele();
            var lblTarih = new LabelControl { Text = "Geliş tarihi:", Anchor = AnchorStyles.Top | AnchorStyles.Right };
            lblTarih.Appearance.ForeColor = Renk.SoluYazi;
            lblOzet = new LabelControl { AutoSizeMode = LabelAutoSizeMode.None, Size = new Size(340, 20), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            lblOzet.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lblOzet.Appearance.Font = new Font("Segoe UI Semibold", 9.75F);
            lblOzet.Appearance.ForeColor = Renk.Mor;
            ust.Controls.AddRange(new Control[] { baslik, alt, pnlFiltre, lblTarih, dateBas, dateBit, lblOzet });
            ust.Resize += (s, e) =>
            {
                dateBit.Location = new Point(ust.Width - 136, 12);
                dateBas.Location = new Point(ust.Width - 262, 12);
                lblTarih.Location = new Point(ust.Width - 340, 16);
                lblOzet.Location = new Point(ust.Width - 356, 44);
                pnlFiltre.MaximumSize = new Size(Math.Max(200, ust.Width - 24), 0);
                int h = pnlFiltre.Top + pnlFiltre.PreferredSize.Height + 8;
                if (ust.Height != h) ust.Height = h;
            };
            pnlFiltre.SizeChanged += (s, e) => { int h = pnlFiltre.Bottom + 8; if (ust.Height != h) ust.Height = h; };

            // ---- alt: işlemler (sığmazsa ikinci satıra geçer)
            var akis = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom, WrapContents = true, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new System.Windows.Forms.Padding(12, 10, 12, 8), BackColor = Color.White
            };
            akis.Paint += (s, e) => { using (var p = new Pen(Renk.Kenar)) e.Graphics.DrawLine(p, 0, 0, akis.Width, 0); };
            akis.Controls.Add(Buton("Detay / Geçmiş", true, (s, e) => DetayAc()));
            akis.Controls.Add(Buton("QR Kod", false, (s, e) => QrAc()));
            cmbYeniDurum = new ComboBoxEdit { Width = 150, Margin = new System.Windows.Forms.Padding(14, 4, 4, 4) };
            cmbYeniDurum.Properties.Items.AddRange(FrmServisKayitlari.Durumlar);
            cmbYeniDurum.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmbYeniDurum.Properties.NullValuePrompt = "Yeni durum seçin";
            akis.Controls.Add(cmbYeniDurum);
            akis.Controls.Add(Buton("Durumu Güncelle", false, (s, e) => DurumGuncelle()));
            akis.Controls.Add(Buton("Müşteriye Mail", false, (s, e) => Bildir(false)));
            akis.Controls.Add(Buton("Müşteriye SMS", false, (s, e) => Bildir(true)));
            akis.Controls.Add(Buton("Excel'e Aktar", false, (s, e) => ExceleAktar()));

            // ---- tablo
            var orta = new Panel { Dock = DockStyle.Fill, Padding = new System.Windows.Forms.Padding(16, 0, 16, 10), BackColor = Renk.Zemin };
            grid = new GridControl { Dock = DockStyle.Fill };
            view = new GridView(grid);
            grid.MainView = view;
            Gorunum.GridAyarla(view);
            view.RowHeight = 32;
            view.OptionsView.ShowGroupPanel = false;
            view.CustomDrawCell += DurumHapCiz;
            view.RowStyle += (s, e) =>
            {
                if (e.RowHandle < 0) return;
                if (view.GetRow(e.RowHandle) is Satir r && r.GECIKTI) { e.Appearance.BackColor = Color.FromArgb(254, 236, 236); e.HighPriority = true; }
            };
            view.DoubleClick += (s, e) => DetayAc();
            orta.Controls.Add(grid);

            // Pano (Kanban) görünümü: her durum bir sütun, cihazlar kart olarak
            pano = new KartGorunumu(grid, view, "ISLEMID",
                "<div class='kart'><div class='govde'><div class='ust'>${UST}</div>" +
                "<div class='baslik'>${URUN}</div><div class='satir'>${ALT}</div>" +
                "<div class='satir soluk'>${MUSTERI}</div><div><span class='kirmizi-yazi'>${GECYAZI}</span></div></div></div>",
                null,
                new Size(250, 108), r =>
                {
                    r["UST"] = KartGorunumu.Birlestir(KartGorunumu.M(r, "SERVISNO"), KartGorunumu.M(r, "GUN") + " gün");
                    r["ALT"] = KartGorunumu.Birlestir(KartGorunumu.M(r, "MARKA"), KartGorunumu.M(r, "SERINO"));
                    r["GECYAZI"] = r["GECIKTI"] != DBNull.Value && Convert.ToBoolean(r["GECIKTI"]) ? "● Gecikti" : "";
                }, "UST", "ALT", "GECYAZI");
            pano.KanbanYap("DURUM", FrmServisKayitlari.Durumlar, FrmGosterge.DurumRengi);
            pano.KartCiftTiklandi += DetayAc;
            var dugmeler = pano.Dugmeler("Pano", "Liste");
            dugmeler.Location = new Point(200, 12);
            ust.Controls.Add(dugmeler);
            pano.Goster(false);

            Controls.Add(orta);
            Controls.Add(akis);
            Controls.Add(ust);
        }

        private static SimpleButton Buton(string metin, bool birincil, EventHandler tikla)
        {
            var b = new SimpleButton { Text = metin, Height = 34, Margin = new System.Windows.Forms.Padding(4, 0, 4, 0) };
            b.Width = TextRenderer.MeasureText(metin, new Font("Segoe UI", 9.75F)).Width + 32;
            if (birincil)
            {
                b.Appearance.BackColor = Renk.Mor; b.Appearance.ForeColor = Color.White;
                b.Appearance.Options.UseBackColor = b.Appearance.Options.UseForeColor = true;
            }
            b.Click += tikla;
            return b;
        }

        private void FrmServisListesi_Load(object sender, EventArgs e) { Listele(); }

        /// <summary>Kayıtları veritabanından yeniden okur.</summary>
        public void Listele()
        {
            int? secili = SeciliId;
            DateTime bugun = DateTime.Today;
            using (var db = new DbTeknikServisEntities())
            {
                var ham = (from k in db.TBLURUNKABUL
                           select new
                           {
                               k.ISLEMID, k.SERINO, URUN = k.TBLURUN.AD, k.TBLURUN.MARKA, KATEGORI = k.TBLURUN.TBLKATEGORI.AD,
                               MUSTERI = k.TBLCARI.AD + " " + k.TBLCARI.SOYAD, k.TBLCARI.TELEFON,
                               TEKNISYEN = k.TBLPERSONEL.AD + " " + k.TBLPERSONEL.SOYAD,
                               k.GELISTARIH, k.CIKISTARIHI, k.DURUM, k.ARIZA,
                               UCRET = k.TBLARIZADETAY.Where(a => !a.SORUN.StartsWith("[AI]")).OrderByDescending(a => a.ARIZAID)
                                        .Select(a => a.NETFIYAT ?? a.ONFIYAT).FirstOrDefault()
                           }).ToList();
                tumKayitlar = ham.Select(k =>
                {
                    bool acik = FrmGosterge.DevamDurumlari.Contains(k.DURUM);
                    DateTime son = acik ? bugun : (k.CIKISTARIHI ?? bugun);
                    int gun = k.GELISTARIH == null ? 0 : Math.Max(0, (int)(son.Date - k.GELISTARIH.Value.Date).TotalDays);
                    return new Satir
                    {
                        ISLEMID = k.ISLEMID, SERVISNO = "TS-" + k.ISLEMID.ToString("0000"), SERINO = k.SERINO, URUN = k.URUN, MARKA = k.MARKA,
                        KATEGORI = k.KATEGORI, MUSTERI = k.MUSTERI, TELEFON = k.TELEFON, TEKNISYEN = k.TEKNISYEN,
                        GELIS = k.GELISTARIH, CIKIS = k.CIKISTARIHI, GUN = gun, DURUM = k.DURUM, ARIZA = k.ARIZA, UCRET = k.UCRET,
                        GECIKTI = acik && gun > FrmGosterge.GecikmeGun
                    };
                }).OrderByDescending(k => k.GELIS).ThenByDescending(k => k.ISLEMID).ToList();
            }
            Filtrele();
            if (secili != null)
            {
                int h = view.LocateByValue("ISLEMID", secili.Value);
                if (h >= 0) view.FocusedRowHandle = h;
            }
        }

        private IEnumerable<Satir> FiltreUygula(IEnumerable<Satir> l, string f)
        {
            switch (f)
            {
                case Tumu: return l;
                case Devam: return l.Where(k => FrmGosterge.DevamDurumlari.Contains(k.DURUM));
                case Geciken: return l.Where(k => k.GECIKTI);
                default: return l.Where(k => k.DURUM == f);
            }
        }

        private void Filtrele()
        {
            var tarihli = tumKayitlar.AsEnumerable();
            if (dateBas.EditValue is DateTime b) tarihli = tarihli.Where(k => k.GELIS >= b.Date);
            if (dateBit.EditValue is DateTime s) tarihli = tarihli.Where(k => k.GELIS < s.Date.AddDays(1));
            var liste = tarihli.ToList();

            foreach (var kv in filtreButonlari)
            {
                int adet = FiltreUygula(liste, kv.Key).Count();
                var btn = kv.Value;
                btn.Text = kv.Key + " (" + adet + ")";
                bool secili = kv.Key == seciliFiltre;
                Color renk = kv.Key == Geciken && adet > 0 ? Renk.Kirmizi : Renk.Mor;
                btn.Appearance.BackColor = secili ? renk : Color.White;
                btn.Appearance.ForeColor = secili ? Color.White : (kv.Key == Geciken && adet > 0 ? Renk.Kirmizi : Renk.Yazi);
                btn.Appearance.Options.UseBackColor = btn.Appearance.Options.UseForeColor = true;
                btn.Appearance.Font = new Font("Segoe UI", 9.75F, secili ? FontStyle.Bold : FontStyle.Regular);
                btn.Appearance.Options.UseFont = true;
            }

            var gorunen = FiltreUygula(liste, seciliFiltre).ToList();
            grid.DataSource = gorunen;
            Gorunum.Basliklar(view, "SERVISNO", "Servis No", "SERINO", "Seri No", "URUN", "Ürün", "MARKA", "Marka", "KATEGORI", "Kategori",
                "MUSTERI", "Müşteri", "TELEFON", "Telefon", "TEKNISYEN", "Teknisyen", "GELIS", "Geliş", "CIKIS", "Çıkış",
                "GUN", "Gün", "DURUM", "Durum", "ARIZA", "Müşterinin Şikâyeti", "UCRET", "Ücret");
            Gorunum.KolonGizle(view, "ISLEMID");
            Gorunum.KolonGizle(view, "GECIKTI");
            Gorunum.ParaKolonu(view, "UCRET");
            var servisNo = view.Columns["SERVISNO"];
            if (servisNo != null) { servisNo.AppearanceCell.ForeColor = Renk.Mor; servisNo.AppearanceCell.Font = new Font("Segoe UI Semibold", 9.75F); }
            var gunKolon = view.Columns["GUN"];
            if (gunKolon != null) gunKolon.ToolTip = "Serviste geçen gün (açık kayıtlarda bugüne kadar)";

            int acik = gorunen.Count(k => FrmGosterge.DevamDurumlari.Contains(k.DURUM));
            decimal ciro = gorunen.Sum(k => k.UCRET ?? 0);
            lblOzet.Text = gorunen.Count + " kayıt  •  " + acik + " açık  •  " + ciro.ToString("c0");
        }

        private void DurumHapCiz(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.FieldName != "DURUM") return;
            string d = Convert.ToString(e.CellValue);
            if (d.Length == 0) return;
            Color c = FrmGosterge.DurumRengi(d);
            e.Appearance.FillRectangle(e.Cache, e.Bounds);
            var g = e.Cache.Graphics;
            Ciz.Kalite(g);
            using (var font = new Font("Segoe UI Semibold", 8.75F))
            {
                Size olcu = TextRenderer.MeasureText(d, font);
                var r = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + (e.Bounds.Height - 24) / 2, olcu.Width + 18, 24);
                using (var p = Ciz.Yuvarlak(r, 12))
                using (var b = new SolidBrush(Color.FromArgb(38, c)))
                    g.FillPath(b, p);
                TextRenderer.DrawText(g, d, font, r, c, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            e.Handled = true;
        }

        private int? SeciliId
        {
            get { return view.GetFocusedRow() is Satir r ? r.ISLEMID : (int?)null; }
        }

        private Satir SeciliSatir => view.GetFocusedRow() as Satir;

        private void DetayAc()
        {
            if (SeciliId == null) { Gorunum.Uyari("Önce listeden bir kayıt seçin."); return; }
            using (var frm = new FrmServisDetay(SeciliId.Value)) frm.ShowDialog(ParentForm ?? this);
            Listele();
        }

        private void QrAc()
        {
            var r = SeciliSatir;
            if (r == null) { Gorunum.Uyari("Önce listeden bir kayıt seçin."); return; }
            using (var frm = new FrmQrKod(r.SERINO ?? "")) frm.ShowDialog(ParentForm ?? this);
        }

        private void DurumGuncelle()
        {
            var r = SeciliSatir;
            if (r == null) { Gorunum.Uyari("Önce listeden bir kayıt seçin."); return; }
            string yeni = cmbYeniDurum.Text;
            if (string.IsNullOrEmpty(yeni)) { Gorunum.Uyari("Yanındaki kutudan yeni durumu seçin."); return; }
            if (yeni == r.DURUM) { Gorunum.Bilgi("Kayıt zaten '" + yeni + "' durumunda."); return; }
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    var k = db.TBLURUNKABUL.Find(r.ISLEMID);
                    k.DURUM = yeni;
                    if (yeni == "Teslim Edildi" && k.CIKISTARIHI == null) k.CIKISTARIHI = DateTime.Today;
                    db.SaveChanges();   // TRG_URUNKABUL_TAKIP tetikleyicisi takip geçmişine satır ekler
                }
                Listele();
                if (Gorunum.Onay(r.SERVISNO + " durumu '" + yeni + "' olarak güncellendi.\n\nMüşteriye e-posta ile bilgi gönderilsin mi?"))
                    Ana?.MusteriyeBildir(r.ISLEMID, false);
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private void Bildir(bool sms)
        {
            if (SeciliId == null) { Gorunum.Uyari("Önce listeden bir kayıt seçin."); return; }
            Ana?.MusteriyeBildir(SeciliId.Value, sms);
        }

        private void ExceleAktar()
        {
            using (var dlg = new SaveFileDialog { Filter = "Excel dosyası (*.xlsx)|*.xlsx", FileName = "Servis_Kayitlari_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx" })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    grid.ExportToXlsx(dlg.FileName);
                    if (Gorunum.Onay("Excel dosyası kaydedildi:\n" + dlg.FileName + "\n\nŞimdi açılsın mı?"))
                        System.Diagnostics.Process.Start(dlg.FileName);
                }
                catch (Exception ex) { Gorunum.Hata(ex); }
            }
        }

        /// <summary>Üstteki genel arama kutusundan gelen arama.</summary>
        public void Ara(string metin)
        {
            seciliFiltre = Tumu;
            Filtrele();
            view.ApplyFindFilter(metin);
        }
    }
}
