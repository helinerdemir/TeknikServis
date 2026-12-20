using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Raporlar: rapor türü + tarih aralığı seçilir, veri ızgarada (ve istatistiklerde grafikte) gösterilir;
    /// aynı veri DevExpress XtraReport ile önizlenir, PDF veya Excel olarak kaydedilir.
    /// </summary>
    public partial class FrmRaporlar : XtraForm
    {
        private static readonly string[] Turler =
        {
            "Servis Kayıtları", "Satışlar", "Giderler", "Stok Durumu",
            "Marka İstatistikleri", "Kategori İstatistikleri", "Aylık Gelir - Gider", "Fatura Yazdır"
        };

        private ListBoxControl lstRapor;
        private DateEdit dateBas, dateBit;
        private LookUpEdit lkpFatura;
        private LabelControl lblFatura, lblBaslik, lblOzet;
        private GridControl grid;
        private GridView view;
        private ChartControl chart;

        private DataTable veri;
        private List<RaporKolonu> kolonlar;
        private string baslik, altBaslik;
        private bool yatay;

        /// <summary>SP_KATEGORI_URUN_SAYILARI saklı yordamının döndürdüğü satır.</summary>
        public class KategoriSayisi { public string KATEGORI { get; set; } public int ADET { get; set; } }

        public FrmRaporlar()
        {
            InitializeComponent();
            ArayuzOlustur();
        }

        private void ArayuzOlustur()
        {
            BackColor = Renk.Zemin;

            // ---- sağ: başlık + grafik + ızgara
            var sag = new PanelControl { Dock = DockStyle.Fill, BorderStyle = BorderStyles.NoBorder, Padding = new System.Windows.Forms.Padding(12) };
            grid = new GridControl { Dock = DockStyle.Fill };
            view = new GridView(grid);
            grid.MainView = view;
            Gorunum.GridAyarla(view);
            view.OptionsView.ShowFooter = true;
            chart = new ChartControl { Dock = DockStyle.Top, Height = 240, Visible = false, BackColor = Color.White };
            chart.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            var ust = new PanelControl { Dock = DockStyle.Top, Height = 62, BorderStyle = BorderStyles.NoBorder };
            lblBaslik = new LabelControl { Location = new Point(4, 4), Text = "Raporlar" };
            lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 16F);
            lblBaslik.Appearance.ForeColor = Renk.Yazi;
            lblOzet = new LabelControl { Location = new Point(6, 38), Text = "Soldan rapor türünü seçip Listele'ye basın." };
            lblOzet.Appearance.ForeColor = Renk.SoluYazi;
            ust.Controls.Add(lblBaslik); ust.Controls.Add(lblOzet);
            sag.Controls.Add(grid); sag.Controls.Add(chart); sag.Controls.Add(ust);

            // ---- sol: seçimler
            var sol = new XtraScrollableControl { Dock = DockStyle.Left, Width = 300 };
            int y = 14;
            sol.Controls.Add(Baslik("Rapor Türü", ref y));
            lstRapor = new ListBoxControl { Location = new Point(14, y), Size = new Size(258, 214) };
            lstRapor.Items.AddRange(Turler);
            lstRapor.ItemHeight = 24;
            lstRapor.SelectedIndexChanged += (s, e) => TurDegisti();
            lstRapor.DoubleClick += (s, e) => Listele();
            sol.Controls.Add(lstRapor);
            y += 222;
            sol.Controls.Add(Baslik("Başlangıç Tarihi", ref y));
            dateBas = new DateEdit { Location = new Point(14, y), Size = new Size(258, 28) };
            sol.Controls.Add(dateBas); y += 38;
            sol.Controls.Add(Baslik("Bitiş Tarihi", ref y));
            dateBit = new DateEdit { Location = new Point(14, y), Size = new Size(258, 28) };
            sol.Controls.Add(dateBit); y += 38;
            int faturaY = y;
            lblFatura = Baslik("Fatura", ref y);
            lkpFatura = new LookUpEdit { Location = new Point(14, y), Size = new Size(258, 28) };
            lkpFatura.Properties.NullText = "Fatura seçin";
            sol.Controls.Add(lblFatura); sol.Controls.Add(lkpFatura);
            y += 48;
            sol.Controls.Add(Buton("Listele", true, ref y, (s, e) => Listele()));
            sol.Controls.Add(Buton("Rapor Önizleme / Yazdır", false, ref y, (s, e) => Onizle()));
            sol.Controls.Add(Buton("PDF Olarak Kaydet", false, ref y, (s, e) => DisaAktar("pdf")));
            sol.Controls.Add(Buton("Excel Olarak Kaydet", false, ref y, (s, e) => DisaAktar("xlsx")));

            Controls.Add(sag);
            Controls.Add(sol);
        }

        private static LabelControl Baslik(string metin, ref int y)
        {
            var l = new LabelControl { Text = metin, Location = new Point(14, y) };
            l.Appearance.Font = new Font("Segoe UI Semibold", 9.5F);
            l.Appearance.ForeColor = Renk.Yazi;
            y += 22;
            return l;
        }

        private static SimpleButton Buton(string metin, bool birincil, ref int y, EventHandler tikla)
        {
            var b = new SimpleButton { Text = metin, Location = new Point(14, y), Size = new Size(258, 36) };
            if (birincil)
            {
                b.Appearance.BackColor = Renk.Mor; b.Appearance.ForeColor = Color.White;
                b.Appearance.Options.UseBackColor = b.Appearance.Options.UseForeColor = true;
            }
            b.Click += tikla;
            y += 44;
            return b;
        }

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            dateBit.DateTime = DateTime.Today;
            dateBas.DateTime = new DateTime(DateTime.Today.Year, 1, 1);
            FaturalariYukle();
            lstRapor.SelectedIndex = 0;
        }

        private void FaturalariYukle()
        {
            using (var db = new DbTeknikServisEntities())
            {
                lkpFatura.Properties.DataSource = db.TBLFATURABILGI.OrderByDescending(f => f.ID)
                    .Select(f => new { f.ID, AD = f.SERI + "-" + f.SIRANO + "  " + f.TBLCARI.AD + " " + f.TBLCARI.SOYAD }).ToList();
            }
            lkpFatura.Properties.DisplayMember = "AD";
            lkpFatura.Properties.ValueMember = "ID";
            lkpFatura.Properties.Columns.Clear();
            lkpFatura.Properties.Columns.Add(new LookUpColumnInfo("AD", "Fatura"));
        }

        /// <summary>Başka ekrandan doğrudan bir faturayı yazdırmak için.</summary>
        public void FaturaSec(int faturaId)
        {
            FaturalariYukle();
            lstRapor.SelectedIndex = Array.IndexOf(Turler, "Fatura Yazdır");
            lkpFatura.EditValue = faturaId;
            Listele();
        }

        private string Secili => lstRapor.SelectedItem as string ?? Turler[0];

        private void TurDegisti()
        {
            bool fatura = Secili == "Fatura Yazdır";
            bool tarihsiz = Secili == "Stok Durumu" || Secili == "Kategori İstatistikleri" || fatura;
            lblFatura.Visible = lkpFatura.Visible = fatura;
            dateBas.Enabled = dateBit.Enabled = !tarihsiz;
        }

        // ================================================================== veri
        private void Listele()
        {
            DateTime bas = dateBas.DateTime.Date, bit = dateBit.DateTime.Date.AddDays(1);
            string aralik = "Tarih aralığı: " + bas.ToString("dd.MM.yyyy") + " - " + bit.AddDays(-1).ToString("dd.MM.yyyy");
            chart.Visible = false;
            chart.Series.Clear();
            yatay = false;
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    switch (Secili)
                    {
                        case "Servis Kayıtları":
                        {
                            var l = (from k in db.TBLURUNKABUL
                                     where k.GELISTARIH >= bas && k.GELISTARIH < bit
                                     orderby k.GELISTARIH
                                     select new { k.ISLEMID, MUSTERI = k.TBLCARI.AD + " " + k.TBLCARI.SOYAD, URUN = k.TBLURUN.AD, k.TBLURUN.MARKA,
                                                  k.SERINO, k.ARIZA, k.DURUM, k.GELISTARIH, k.CIKISTARIHI }).ToList();
                            veri = RaporUretici.Tablo(l.Select(k => new { SERVISNO = "TS-" + k.ISLEMID.ToString("0000"), k.MUSTERI, k.URUN, k.MARKA,
                                                                          k.SERINO, k.ARIZA, k.DURUM, GELIS = k.GELISTARIH, CIKIS = k.CIKISTARIHI }));
                            kolonlar = K(new RaporKolonu("SERVISNO", "Servis No", 0.8f), new RaporKolonu("MUSTERI", "Müşteri", 1.3f),
                                         new RaporKolonu("URUN", "Ürün", 1.6f), new RaporKolonu("MARKA", "Marka"), new RaporKolonu("SERINO", "Seri No", 1.2f),
                                         new RaporKolonu("ARIZA", "Arıza", 2.2f), new RaporKolonu("DURUM", "Durum", 1.1f),
                                         new RaporKolonu("GELIS", "Geliş", 0.9f, "d"), new RaporKolonu("CIKIS", "Çıkış", 0.9f, "d"));
                            baslik = "Servis Kayıtları Raporu"; altBaslik = aralik; yatay = true;
                            break;
                        }
                        case "Satışlar":
                        {
                            var l = (from h in db.TBLURUNHAREKET
                                     where h.TARIH >= bas && h.TARIH < bit
                                     orderby h.TARIH
                                     select new { h.TARIH, URUN = h.TBLURUN.AD, h.TBLURUN.MARKA, MUSTERI = h.TBLCARI.AD + " " + h.TBLCARI.SOYAD,
                                                  PERSONEL = h.TBLPERSONEL.AD + " " + h.TBLPERSONEL.SOYAD, h.SERINO, h.ADET, h.FIYAT }).ToList();
                            veri = RaporUretici.Tablo(l);
                            kolonlar = K(new RaporKolonu("TARIH", "Tarih", 0.9f, "d"), new RaporKolonu("URUN", "Ürün", 1.8f), new RaporKolonu("MARKA", "Marka"),
                                         new RaporKolonu("MUSTERI", "Müşteri", 1.3f), new RaporKolonu("PERSONEL", "Personel", 1.3f),
                                         new RaporKolonu("SERINO", "Seri No", 1.2f), new RaporKolonu("ADET", "Adet", 0.6f, "n0", true),
                                         new RaporKolonu("FIYAT", "Tutar", 1.1f, "c2", true));
                            baslik = "Satış Raporu"; altBaslik = aralik; yatay = true;
                            break;
                        }
                        case "Giderler":
                        {
                            var l = db.TBLGIDER.Where(g => g.TARIH >= bas && g.TARIH < bit).OrderBy(g => g.TARIH)
                                      .Select(g => new { g.TARIH, g.GIDERACIKLAMA, g.TUTAR }).ToList();
                            veri = RaporUretici.Tablo(l);
                            kolonlar = K(new RaporKolonu("TARIH", "Tarih", 1, "d"), new RaporKolonu("GIDERACIKLAMA", "Açıklama", 3),
                                         new RaporKolonu("TUTAR", "Tutar", 1.2f, "c2", true));
                            baslik = "Gider Raporu"; altBaslik = aralik;
                            break;
                        }
                        case "Stok Durumu":
                        {
                            var l = db.TBLURUN.OrderBy(u => u.STOK)
                                      .Select(u => new { u.AD, u.MARKA, KATEGORI = u.TBLKATEGORI.AD, u.STOK, u.ALISFIYAT, u.SATISFIYAT }).ToList();
                            veri = RaporUretici.Tablo(l.Select(u => new { u.AD, u.MARKA, u.KATEGORI, u.STOK, u.ALISFIYAT, u.SATISFIYAT,
                                                                          DEGER = (u.STOK ?? 0) * (u.ALISFIYAT ?? 0),
                                                                          DURUM = (u.STOK ?? 0) <= FrmUrunler.KritikStok ? "Kritik" : "Yeterli" }));
                            kolonlar = K(new RaporKolonu("AD", "Ürün", 2.2f), new RaporKolonu("MARKA", "Marka"), new RaporKolonu("KATEGORI", "Kategori", 1.2f),
                                         new RaporKolonu("STOK", "Stok", 0.6f, "n0", true), new RaporKolonu("ALISFIYAT", "Alış", 1, "c2"),
                                         new RaporKolonu("SATISFIYAT", "Satış", 1, "c2"), new RaporKolonu("DEGER", "Stok Değeri", 1.2f, "c2", true),
                                         new RaporKolonu("DURUM", "Durum", 0.8f));
                            int kritik = l.Count(u => (u.STOK ?? 0) <= FrmUrunler.KritikStok);
                            baslik = "Stok Durumu Raporu"; altBaslik = "Kritik stok sınırı: " + FrmUrunler.KritikStok + " adet  •  Kritik ürün sayısı: " + kritik; yatay = true;
                            break;
                        }
                        case "Marka İstatistikleri":
                        {
                            var servis = db.TBLURUNKABUL.Where(k => k.GELISTARIH >= bas && k.GELISTARIH < bit)
                                           .GroupBy(k => k.TBLURUN.MARKA).Select(g => new { MARKA = g.Key, ADET = g.Count() }).ToList();
                            var satis = db.TBLURUNHAREKET.Where(h => h.TARIH >= bas && h.TARIH < bit)
                                          .GroupBy(h => h.TBLURUN.MARKA).Select(g => new { MARKA = g.Key, ADET = g.Sum(x => (int?)x.ADET) ?? 0, TUTAR = g.Sum(x => x.FIYAT) ?? 0 }).ToList();
                            var urun = db.TBLURUN.GroupBy(u => u.MARKA).Select(g => new { MARKA = g.Key, ADET = g.Count() }).ToList();
                            var markalar = urun.Select(u => u.MARKA).Union(servis.Select(s => s.MARKA)).Where(m => !string.IsNullOrEmpty(m)).Distinct();
                            var l = markalar.Select(m => new
                            {
                                MARKA = m,
                                URUNSAYISI = urun.Where(u => u.MARKA == m).Sum(u => u.ADET),
                                SERVISSAYISI = servis.Where(s => s.MARKA == m).Sum(s => s.ADET),
                                SATISADEDI = satis.Where(s => s.MARKA == m).Sum(s => s.ADET),
                                SATISTUTARI = satis.Where(s => s.MARKA == m).Sum(s => s.TUTAR)
                            }).OrderByDescending(x => x.SERVISSAYISI).ThenByDescending(x => x.SATISADEDI).ToList();
                            veri = RaporUretici.Tablo(l);
                            kolonlar = K(new RaporKolonu("MARKA", "Marka", 1.5f), new RaporKolonu("URUNSAYISI", "Ürün Çeşidi", 1, "n0", true),
                                         new RaporKolonu("SERVISSAYISI", "Servis Kaydı", 1, "n0", true), new RaporKolonu("SATISADEDI", "Satış Adedi", 1, "n0", true),
                                         new RaporKolonu("SATISTUTARI", "Satış Tutarı", 1.3f, "c2", true));
                            baslik = "Marka İstatistikleri"; altBaslik = aralik;
                            ChartCubuk("Servis Kaydı", l.Select(x => new KeyValuePair<string, double>(x.MARKA, x.SERVISSAYISI)),
                                       "Satış Adedi", l.Select(x => new KeyValuePair<string, double>(x.MARKA, x.SATISADEDI)));
                            break;
                        }
                        case "Kategori İstatistikleri":
                        {
                            // Saklı yordam (stored procedure) Entity Framework ile çağrılıyor
                            var l = db.Database.SqlQuery<KategoriSayisi>("EXEC SP_KATEGORI_URUN_SAYILARI").ToList();
                            var servis = db.TBLURUNKABUL.GroupBy(k => k.TBLURUN.TBLKATEGORI.AD).Select(g => new { KAT = g.Key, ADET = g.Count() }).ToList();
                            var t = l.Select(x => new { x.KATEGORI, URUNSAYISI = x.ADET, SERVISSAYISI = servis.Where(s => s.KAT == x.KATEGORI).Sum(s => s.ADET) }).ToList();
                            veri = RaporUretici.Tablo(t);
                            kolonlar = K(new RaporKolonu("KATEGORI", "Kategori", 2), new RaporKolonu("URUNSAYISI", "Ürün Sayısı", 1, "n0", true),
                                         new RaporKolonu("SERVISSAYISI", "Servis Kaydı", 1, "n0", true));
                            baslik = "Kategori İstatistikleri"; altBaslik = "Kaynak: SP_KATEGORI_URUN_SAYILARI saklı yordamı";
                            ChartPasta(t.Where(x => x.URUNSAYISI > 0).Select(x => new KeyValuePair<string, double>(x.KATEGORI, x.URUNSAYISI)));
                            break;
                        }
                        case "Aylık Gelir - Gider":
                        {
                            var satis = db.TBLURUNHAREKET.Where(h => h.TARIH >= bas && h.TARIH < bit).Select(h => new { h.TARIH, h.FIYAT }).ToList();
                            var servis = db.TBLARIZADETAY.Where(a => a.TARIH >= bas && a.TARIH < bit && !a.SORUN.StartsWith("[AI]"))
                                           .Select(a => new { a.TARIH, UCRET = a.NETFIYAT ?? a.ONFIYAT }).ToList();
                            var gider = db.TBLGIDER.Where(g => g.TARIH >= bas && g.TARIH < bit).Select(g => new { g.TARIH, g.TUTAR }).ToList();
                            var tr = new System.Globalization.CultureInfo("tr-TR");
                            var ozet = new List<AyOzet>();
                            for (var ay = new DateTime(bas.Year, bas.Month, 1); ay < bit; ay = ay.AddMonths(1))
                            {
                                DateTime s = ay.AddMonths(1);
                                decimal sa = satis.Where(x => x.TARIH >= ay && x.TARIH < s).Sum(x => x.FIYAT ?? 0);
                                decimal se = servis.Where(x => x.TARIH >= ay && x.TARIH < s).Sum(x => x.UCRET ?? 0);
                                decimal gi = gider.Where(x => x.TARIH >= ay && x.TARIH < s).Sum(x => x.TUTAR ?? 0);
                                ozet.Add(new AyOzet { AY = ay.ToString("MMMM yyyy", tr), SATIS = sa, SERVIS = se, GIDER = gi, NET = sa + se - gi });
                            }
                            veri = RaporUretici.Tablo(ozet);
                            kolonlar = K(new RaporKolonu("AY", "Ay", 1.4f), new RaporKolonu("SATIS", "Satış Geliri", 1, "c2", true),
                                         new RaporKolonu("SERVIS", "Servis Geliri", 1, "c2", true), new RaporKolonu("GIDER", "Gider", 1, "c2", true),
                                         new RaporKolonu("NET", "Net", 1, "c2", true));
                            baslik = "Aylık Gelir - Gider Raporu"; altBaslik = aralik + "\nServis geliri: arıza detaylarındaki net (yoksa ön) fiyatlar";
                            ChartCubuk("Gelir", ozet.Select(x => new KeyValuePair<string, double>(x.AY, (double)(x.SATIS + x.SERVIS))),
                                       "Gider", ozet.Select(x => new KeyValuePair<string, double>(x.AY, (double)x.GIDER)));
                            break;
                        }
                        case "Fatura Yazdır":
                        {
                            if (lkpFatura.EditValue == null) { Gorunum.Uyari("Önce bir fatura seçin."); return; }
                            int id = Convert.ToInt32(lkpFatura.EditValue);
                            var f = db.TBLFATURABILGI.Find(id);
                            var c = f.TBLCARI;
                            var p = f.TBLPERSONEL;
                            var l = db.TBLFATURADETAY.Where(d => d.FATURAID == id).Select(d => new { d.URUN, d.ADET, d.FIYAT, d.TUTAR }).ToList();
                            veri = RaporUretici.Tablo(l);
                            kolonlar = K(new RaporKolonu("URUN", "Ürün / Hizmet", 3), new RaporKolonu("ADET", "Adet", 0.7f, "n0", true),
                                         new RaporKolonu("FIYAT", "Birim Fiyat", 1.2f, "c2"), new RaporKolonu("TUTAR", "Tutar", 1.2f, "c2", true));
                            decimal toplam = l.Sum(x => x.TUTAR ?? 0);
                            baslik = "FATURA  " + f.SERI + "-" + f.SIRANO;
                            altBaslik = "Tarih: " + (f.TARIH?.ToString("dd.MM.yyyy") ?? "-") + "  " + f.SAAT
                                      + "\nMüşteri: " + (c == null ? "-" : c.AD + " " + c.SOYAD) + "   Tel: " + c?.TELEFON
                                      + "\nAdres: " + c?.ADRES + " " + c?.ILCE + "/" + c?.IL
                                      + "\nVergi Dairesi: " + f.VERGIDAIRE + "   Vergi No: " + c?.VERGINO
                                      + "\nDüzenleyen: " + (p == null ? "-" : p.AD + " " + p.SOYAD)
                                      + "   •   KDV dahil genel toplam: " + toplam.ToString("c2");
                            break;
                        }
                    }
                }
                Goster();
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        public class AyOzet { public string AY { get; set; } public decimal SATIS { get; set; } public decimal SERVIS { get; set; } public decimal GIDER { get; set; } public decimal NET { get; set; } }

        private static List<RaporKolonu> K(params RaporKolonu[] k) => k.ToList();

        private void Goster()
        {
            grid.DataSource = null;
            view.Columns.Clear();
            grid.DataSource = veri;
            view.PopulateColumns();
            foreach (var k in kolonlar)
            {
                var col = view.Columns[k.Alan];
                if (col == null) continue;
                col.Caption = k.Baslik;
                if (k.Bicim == "d") { col.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime; col.DisplayFormat.FormatString = "dd.MM.yyyy"; }
                else if (k.Bicim != null) { col.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric; col.DisplayFormat.FormatString = k.Bicim; }
                if (k.Toplam) col.Summary.Add(DevExpress.Data.SummaryItemType.Sum, k.Alan, "{0:" + (k.Bicim ?? "n0") + "}");
            }
            if (kolonlar.Count > 0)
                view.Columns[kolonlar[0].Alan]?.Summary.Add(DevExpress.Data.SummaryItemType.Count, kolonlar[0].Alan, "{0} kayıt");
            view.BestFitColumns();
            lblBaslik.Text = baslik;
            lblOzet.Text = (altBaslik ?? "").Replace("\n", "   •   ") + "   •   " + veri.Rows.Count + " kayıt";
        }

        private void ChartCubuk(string ad1, IEnumerable<KeyValuePair<string, double>> d1, string ad2, IEnumerable<KeyValuePair<string, double>> d2)
        {
            var s1 = new Series(ad1, ViewType.Bar);
            var s2 = new Series(ad2, ViewType.Bar);
            foreach (var p in d1) s1.Points.Add(new SeriesPoint(p.Key, p.Value));
            foreach (var p in d2) s2.Points.Add(new SeriesPoint(p.Key, p.Value));
            ((BarSeriesView)s1.View).Color = Renk.Mor;
            ((BarSeriesView)s2.View).Color = Renk.Turkuaz;
            chart.Series.AddRange(new[] { s1, s2 });
            chart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chart.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            chart.Legend.AlignmentVertical = LegendAlignmentVertical.TopOutside;
            chart.Legend.Direction = LegendDirection.LeftToRight;
            chart.Visible = true;
        }

        private void ChartPasta(IEnumerable<KeyValuePair<string, double>> d)
        {
            var s = new Series("Ürün Sayısı", ViewType.Doughnut);
            foreach (var p in d) s.Points.Add(new SeriesPoint(p.Key, p.Value));
            s.Label.TextPattern = "{A}: {V}";
            chart.Series.Add(s);
            chart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            chart.Visible = true;
        }

        // ================================================================== rapor çıktısı
        private XtraReport Rapor()
        {
            if (veri == null) Listele();
            if (veri == null) return null;
            return RaporUretici.Olustur(baslik, altBaslik, veri, kolonlar, yatay);
        }

        private void Onizle()
        {
            var r = Rapor();
            if (r == null) return;
            var ps = r.PrintingSystem as DevExpress.XtraPrinting.PrintingSystem;
            if (ps != null) ps.PreviewRibbonFormEx.WindowState = FormWindowState.Maximized;
            r.ShowRibbonPreviewDialog();
        }

        private void DisaAktar(string tur)
        {
            var r = Rapor();
            if (r == null) return;
            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = tur == "pdf" ? "PDF dosyası (*.pdf)|*.pdf" : "Excel dosyası (*.xlsx)|*.xlsx";
                dlg.FileName = DosyaAdi(baslik) + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + "." + tur;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    if (tur == "pdf") r.ExportToPdf(dlg.FileName); else r.ExportToXlsx(dlg.FileName);
                    if (Gorunum.Onay("Rapor kaydedildi:\n" + dlg.FileName + "\n\nŞimdi açılsın mı?"))
                        System.Diagnostics.Process.Start(dlg.FileName);
                }
                catch (Exception ex) { Gorunum.Hata(ex); }
            }
        }

        private static string DosyaAdi(string s)
        {
            var sb = new System.Text.StringBuilder();
            foreach (char c in s) sb.Append(char.IsLetterOrDigit(c) ? c : '_');
            return sb.ToString().Trim('_');
        }
    }
}
