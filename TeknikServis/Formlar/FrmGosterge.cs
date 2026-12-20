using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using TeknikServis.Kontroller;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Ana sayfa (gösterge paneli): özet kartlar, aylık servis grafiği, durum dağılımı (tamamlanma oranı),
    /// hızlı işlemler, son servis kayıtları, AI asistan kartı ve bildirimler. Arayüz kodla oluşturulur.
    /// </summary>
    public partial class FrmGosterge : XtraForm
    {
        public const int GecikmeGun = 7;   // 7 günden uzun süren açık kayıt "gecikmiş" sayılır
        public static readonly string[] DevamDurumlari = { "Kabul Edildi", "Arıza Tespiti", "Tamirde", "Parça Bekliyor" };
        public static readonly string[] BitenDurumlar = { "Tamamlandı", "Teslim Edildi" };

        private class KategoriAdet { public string KATEGORI { get; set; } public int ADET { get; set; } }

        private LabelControl lblHosgeldin;
        private GradyanKart kToplam, kDevam, kTamam, kGeciken;
        private ChartControl chartAylik, chartDurum;
        private GridControl gridSon;
        private BeyazKart kartBildirim;

        public FrmGosterge()
        {
            InitializeComponent();
            ArayuzOlustur();
        }

        private void FrmGosterge_Load(object sender, EventArgs e) { Yenile(); }

        private FrmAnaForm Ana => ParentForm as FrmAnaForm;

        // ------------------------------------------------------------------ arayüz
        private void ArayuzOlustur()
        {
            BackColor = Renk.Zemin;
            AutoScroll = true;
            AutoScrollMinSize = new Size(900, 740);

            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 4, Padding = new Padding(14, 8, 14, 8), BackColor = Renk.Zemin };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 116));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 300));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // başlık
            var pnlBaslik = new Panel { Dock = DockStyle.Fill, BackColor = Renk.Zemin, Margin = new Padding(0) };
            lblHosgeldin = new LabelControl { AllowHtmlString = true, Location = new Point(10, 6) };
            lblHosgeldin.Appearance.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            var lblAlt = new LabelControl { Text = "Teknik servis süreçleri, cihaz takibi ve raporlarını buradan yönetebilirsin.", Location = new Point(12, 46) };
            lblAlt.Appearance.Font = new Font("Segoe UI", 10.5F);
            lblAlt.Appearance.ForeColor = Renk.SoluYazi;
            pnlBaslik.Controls.Add(lblHosgeldin); pnlBaslik.Controls.Add(lblAlt);
            t.Controls.Add(pnlBaslik, 0, 0); t.SetColumnSpan(pnlBaslik, 3);

            // özet kartları
            var kartlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = new Padding(0), BackColor = Renk.Zemin };
            for (int i = 0; i < 4; i++) kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            kToplam = Kart("Toplam Servis", Ik.Tamir, Renk.Mor, Renk.MorKoyu);
            kDevam = Kart("Devam Eden", Ik.Ayar, Renk.Mavi, Color.FromArgb(37, 99, 235));
            kTamam = Kart("Tamamlanan", Ik.Tamam, Renk.Yesil, Color.FromArgb(5, 122, 85));
            kGeciken = Kart("Geciken", Ik.Uyari, Renk.Kirmizi, Color.FromArgb(190, 30, 45));
            kartlar.Controls.AddRange(new Control[] { kToplam, kDevam, kTamam, kGeciken });
            t.Controls.Add(kartlar, 0, 1); t.SetColumnSpan(kartlar, 3);

            // aylık grafik
            chartAylik = YeniGrafik();
            t.Controls.Add(Sarmala("Aylık Servis Durumu", Ik.Grafik, chartAylik), 0, 2);
            // durum dağılımı
            chartDurum = YeniGrafik();
            t.Controls.Add(Sarmala("Servis Durumu Dağılımı", Ik.Grafik, chartDurum), 1, 2);
            // hızlı işlemler
            var hizli = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, BackColor = Color.White };
            hizli.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); hizli.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            for (int i = 0; i < 3; i++) hizli.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3F));
            hizli.Controls.Add(Hizli("Yeni Servis Kaydı", Ik.Ekle, "arizaKabul", true));
            hizli.Controls.Add(Hizli("Servis Sorgula", Ik.Ara, "servisKayitlari", false));
            hizli.Controls.Add(Hizli("Ürün / Cihaz Kaydı", Ik.Cihaz, "urunEkle", false));
            hizli.Controls.Add(Hizli("Müşteri Kaydı", Ik.Kisiler, "cariler", false));
            hizli.Controls.Add(Hizli("QR Kod Oluştur", Ik.Qr, "qrKod", false));
            hizli.Controls.Add(Hizli("AI Arıza Analizi", Ik.Ampul, "aiAsistan", false));
            t.Controls.Add(Sarmala("Hızlı İşlemler", Ik.Ekle, hizli), 2, 2);

            // son servis kayıtları
            gridSon = new GridControl { Dock = DockStyle.Fill, MainView = new GridView() };
            var v = (GridView)gridSon.MainView;
            Gorunum.GridAyarla(v);
            v.OptionsFind.AlwaysVisible = false;
            v.OptionsView.ShowGroupPanel = false;
            v.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
            v.OptionsView.EnableAppearanceEvenRow = false;
            v.RowHeight = 36;
            v.RowCellStyle += (s, e) =>
            {
                if (e.Column.FieldName == "SERVISNO") { e.Appearance.ForeColor = Renk.Mor; e.Appearance.FontStyleDelta = FontStyle.Bold; }
            };
            v.CustomDrawCell += DurumHapCiz;
            v.DoubleClick += (s, e) => Ana?.Ac("servisKayitlari");
            var kartSon = Sarmala("Son Servis Kayıtları", Ik.Liste, gridSon);
            kartSon.SagLink = "Tüm Kayıtlar";
            kartSon.SagLinkTiklandi += (s, e) => Ana?.Ac("servisKayitlari");
            t.Controls.Add(kartSon, 0, 3); t.SetColumnSpan(kartSon, 2);

            // sağ alt: AI kartı + bildirimler
            var sag = new Panel { Dock = DockStyle.Fill, BackColor = Renk.Zemin, Margin = new Padding(0) };
            kartBildirim = new BeyazKart { Text = "Bildirimler", Ikon = Ik.Zil, Dock = DockStyle.Fill };
            var ai = new AiBanner { Dock = DockStyle.Top };
            ai.Click += (s, e) => Ana?.Ac("aiAsistan");
            var bosluk = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Renk.Zemin };
            sag.Controls.Add(kartBildirim); sag.Controls.Add(bosluk); sag.Controls.Add(ai);
            t.Controls.Add(sag, 2, 3);

            Controls.Add(t);
        }

        private static GradyanKart Kart(string baslik, string ikon, Color r1, Color r2) =>
            new GradyanKart { Baslik = baslik, Ikon = ikon, Renk1 = r1, Renk2 = r2, Dock = DockStyle.Fill, Deger = "-" };

        private static ChartControl YeniGrafik()
        {
            var c = new ChartControl { Dock = DockStyle.Fill, BackColor = Color.White };
            c.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            return c;
        }

        private static BeyazKart Sarmala(string baslik, string ikon, Control icerik)
        {
            var k = new BeyazKart { Text = baslik, Ikon = ikon, Dock = DockStyle.Fill };
            k.Controls.Add(icerik);
            return k;
        }

        private HizliButon Hizli(string metin, string ikon, string anahtar, bool birincil)
        {
            var b = new HizliButon { Text = metin, Ikon = ikon, Birincil = birincil, Dock = DockStyle.Fill };
            b.Click += (s, e) => Ana?.Ac(anahtar);
            return b;
        }

        // Durum sütununu renkli "hap" (etiket) olarak çiz
        private void DurumHapCiz(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.FieldName != "DURUM") return;
            string d = Convert.ToString(e.CellValue);
            Color c = DurumRengi(d);
            e.Appearance.FillRectangle(e.Cache, e.Bounds);
            var g = e.Cache.Graphics;
            Ciz.Kalite(g);
            var font = new Font("Segoe UI Semibold", 8.75F);
            Size olcu = TextRenderer.MeasureText(d, font);
            var r = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + (e.Bounds.Height - 24) / 2, olcu.Width + 18, 24);
            using (var p = Ciz.Yuvarlak(r, 12))
            using (var b = new SolidBrush(Color.FromArgb(38, c)))
                g.FillPath(b, p);
            TextRenderer.DrawText(g, d, font, r, c, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            font.Dispose();
            e.Handled = true;
        }

        public static Color DurumRengi(string durum)
        {
            switch (durum)
            {
                case "Tamamlandı": case "Teslim Edildi": return Renk.Yesil;
                case "Tamirde": case "Arıza Tespiti": return Renk.Amber;
                case "Parça Bekliyor": return Color.FromArgb(234, 88, 12);
                case "Gecikti": case "İade": return Renk.Kirmizi;
                default: return Renk.Mor;
            }
        }

        // ------------------------------------------------------------------ veri
        public void Yenile()
        {
            try
            {
                string ad = string.IsNullOrEmpty(Oturum.KullaniciAdi) ? "Yönetici" : Oturum.KullaniciAdi;
                ad = char.ToUpper(ad[0]) + ad.Substring(1);
                lblHosgeldin.Text = "<color=31,35,64>Hoş Geldin, </color><color=109,74,255>" + ad + "</color>";

                using (var db = new DbTeknikServisEntities())
                {
                    var kayitlar = db.TBLURUNKABUL.Select(k => new { k.ISLEMID, k.DURUM, k.GELISTARIH, k.CIKISTARIHI }).ToList();
                    DateTime sinir = DateTime.Today.AddDays(-GecikmeGun);
                    DateTime ayBasi = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                    int toplam = kayitlar.Count;
                    int devam = kayitlar.Count(k => DevamDurumlari.Contains(k.DURUM));
                    int tamam = kayitlar.Count(k => BitenDurumlar.Contains(k.DURUM));
                    int geciken = kayitlar.Count(k => DevamDurumlari.Contains(k.DURUM) && k.GELISTARIH < sinir);
                    int buAy = kayitlar.Count(k => k.GELISTARIH >= ayBasi);

                    KartYaz(kToplam, toplam, "Bu ay +" + buAy + " yeni kayıt");
                    KartYaz(kDevam, devam, "Kabul, tespit, tamir, parça");
                    KartYaz(kTamam, tamam, toplam == 0 ? "" : "%" + (100 * tamam / toplam) + " tamamlanma");
                    KartYaz(kGeciken, geciken, GecikmeGun + " günden uzun süren");

                    AylikGrafik(kayitlar.Select(k => k.GELISTARIH).ToList(), kayitlar.Where(k => k.CIKISTARIHI != null).Select(k => k.CIKISTARIHI).ToList());
                    int bekleyen = kayitlar.Count(k => k.DURUM == "Kabul Edildi" && !(k.GELISTARIH < sinir));
                    DurumGrafik(tamam, devam - geciken - bekleyen, geciken, bekleyen, toplam);

                    gridSon.DataSource = (from k in db.TBLURUNKABUL
                                          orderby k.GELISTARIH descending, k.ISLEMID descending
                                          select new
                                          {
                                              k.ISLEMID,
                                              MUSTERI = k.TBLCARI.AD + " " + k.TBLCARI.SOYAD,
                                              CIHAZ = k.TBLURUN.AD,
                                              k.ARIZA,
                                              k.DURUM,
                                              k.GELISTARIH
                                          }).Take(8).ToList()
                                         .Select(k => new { SERVISNO = "TS-" + k.ISLEMID.ToString("0000"), k.MUSTERI, k.CIHAZ, k.ARIZA, k.DURUM, k.GELISTARIH }).ToList();
                    Gorunum.Basliklar((GridView)gridSon.MainView, "SERVISNO", "Servis No", "MUSTERI", "Müşteri", "CIHAZ", "Cihaz",
                        "ARIZA", "Arıza Açıklaması", "DURUM", "Durum", "GELISTARIH", "Kayıt Tarihi");

                    int kritik = db.TBLURUN.Count(u => u.STOK <= FrmUrunler.KritikStok);
                    int mesaj = db.TBLMESAJ.Count(m => m.OKUNDU != true);
                    DateTime bugun = DateTime.Today;
                    int bugunBiten = kayitlar.Count(k => k.CIKISTARIHI >= bugun);
                    Bildirimler(geciken, devam, bugunBiten, kritik, mesaj);
                }
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private static void KartYaz(GradyanKart k, int deger, string alt)
        {
            k.Deger = deger.ToString("N0");
            k.AltMetin = alt;
            k.Invalidate();
        }

        private void AylikGrafik(List<DateTime?> acilan, List<DateTime?> biten)
        {
            chartAylik.Series.Clear();
            var tr = new CultureInfo("tr-TR");
            var sAcilan = new Series("Açılan Servis", ViewType.Spline);
            var sBiten = new Series("Tamamlanan Servis", ViewType.Spline);
            DateTime ilkAy = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-11);
            for (int i = 0; i < 12; i++)
            {
                DateTime ay = ilkAy.AddMonths(i), sonraki = ay.AddMonths(1);
                string etiket = tr.DateTimeFormat.GetAbbreviatedMonthName(ay.Month);
                sAcilan.Points.Add(new SeriesPoint(etiket, acilan.Count(d => d >= ay && d < sonraki)));
                sBiten.Points.Add(new SeriesPoint(etiket, biten.Count(d => d >= ay && d < sonraki)));
            }
            foreach (var s in new[] { sAcilan, sBiten })
            {
                var view = (SplineSeriesView)s.View;
                view.Color = s == sAcilan ? Renk.Mor : Renk.Turkuaz;
                view.LineStyle.Thickness = 3;
                view.MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;
                chartAylik.Series.Add(s);
            }
            chartAylik.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartAylik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            chartAylik.Legend.AlignmentVertical = LegendAlignmentVertical.TopOutside;
            chartAylik.Legend.Direction = LegendDirection.LeftToRight;
            chartAylik.Legend.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
        }

        private void DurumGrafik(int tamam, int devam, int geciken, int bekleyen, int toplam)
        {
            chartDurum.Series.Clear();
            var s = new Series("Durum", ViewType.Doughnut);
            s.Points.Add(new SeriesPoint("Tamamlandı", tamam) { Color = Renk.Yesil });
            s.Points.Add(new SeriesPoint("Devam Ediyor", Math.Max(0, devam)) { Color = Renk.Amber });
            s.Points.Add(new SeriesPoint("Gecikti", geciken) { Color = Renk.Kirmizi });
            s.Points.Add(new SeriesPoint("Beklemede", bekleyen) { Color = Renk.Mor });
            s.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            s.LegendTextPattern = "{A}:  {V}";
            var view = (DoughnutSeriesView)s.View;
            view.HoleRadiusPercent = 68;
            view.TotalLabel.Visible = true;
            view.TotalLabel.TextPattern = "%" + (toplam == 0 ? 0 : 100 * tamam / toplam);
            chartDurum.Series.Add(s);
            chartDurum.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chartDurum.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.RightOutside;
            chartDurum.Legend.AlignmentVertical = LegendAlignmentVertical.Center;
            chartDurum.Legend.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
        }

        private void Bildirimler(int geciken, int devam, int bugunBiten, int kritik, int mesaj)
        {
            foreach (Control c in kartBildirim.Controls.OfType<BildirimSatiri>().ToList()) { kartBildirim.Controls.Remove(c); c.Dispose(); }
            var liste = new List<BildirimSatiri>
            {
                new BildirimSatiri { Text = geciken + " adet servis kaydı gecikmede.", Ikon = Ik.Uyari, IkonRenk = Renk.Kirmizi, Zaman = "Az önce" },
                new BildirimSatiri { Text = devam + " adet servis kaydı devam ediyor.", Ikon = Ik.Bilgi, IkonRenk = Renk.Mor, Zaman = "Güncel" },
                new BildirimSatiri { Text = "Bugün " + bugunBiten + " adet servis tamamlandı.", Ikon = Ik.Tamam, IkonRenk = Renk.Yesil, Zaman = "Bugün" },
                new BildirimSatiri { Text = kritik + " ürün kritik stok seviyesinde.", Ikon = Ik.Kutu, IkonRenk = Renk.Amber, Zaman = "Stok" },
                new BildirimSatiri { Text = mesaj + " okunmamış web mesajı var.", Ikon = Ik.Mail, IkonRenk = Renk.Mavi, Zaman = "Web sitesi" }
            };
            // Dock=Top olan kontroller ters sırada eklenir ki liste yukarıdan aşağı doğru dizilsin
            for (int i = liste.Count - 1; i >= 0; i--) kartBildirim.Controls.Add(liste[i]);
        }
    }
}
