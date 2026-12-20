using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace TeknikServis.Yardimcilar
{
    /// <summary>Rapordaki bir sütunun tanımı.</summary>
    public class RaporKolonu
    {
        public string Alan, Baslik, Bicim;   // Bicim: "c2" para, "d" tarih, "n0" sayı
        public float Oran = 1;               // genişlik oranı
        public bool Toplam;                  // rapor sonunda toplamı alınsın mı

        public RaporKolonu(string alan, string baslik, float oran = 1, string bicim = null, bool toplam = false)
        { Alan = alan; Baslik = baslik; Oran = oran; Bicim = bicim; Toplam = toplam; }
    }

    /// <summary>
    /// DevExpress XtraReport'u kodla oluşturur: başlık, sütun başlıkları, veri satırları (ExpressionBinding),
    /// toplam satırı (XRSummary) ve sayfa numarası. Tüm raporlar aynı kurumsal görünümü kullanır.
    /// </summary>
    public static class RaporUretici
    {
        private static readonly Color Mor = Color.FromArgb(109, 74, 255);
        private static readonly Color Lacivert = Color.FromArgb(22, 25, 58);
        private static readonly Color Cizgi = Color.FromArgb(225, 227, 240);

        /// <summary>Herhangi bir listeyi (anonim tipler dahil) DataTable'a çevirir.</summary>
        public static DataTable Tablo<T>(IEnumerable<T> liste)
        {
            var dt = new DataTable("Veri");
            var ozellikler = typeof(T).GetProperties();
            foreach (var p in ozellikler)
                dt.Columns.Add(p.Name, Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType);
            foreach (var x in liste)
                dt.Rows.Add(ozellikler.Select(p => p.GetValue(x) ?? DBNull.Value).ToArray());
            return dt;
        }

        public static XtraReport Olustur(string baslik, string altBaslik, DataTable veri, IList<RaporKolonu> kolonlar, bool yatay)
        {
            var r = new XtraReport { DataSource = veri, DataMember = veri.TableName, Landscape = yatay, PaperKind = DXPaperKind.A4 };
            r.Font = new DXFont("Segoe UI", 8.5f);
            r.DisplayName = baslik;
            float genislik = r.PageWidth - r.Margins.Left - r.Margins.Right;
            float oranToplam = kolonlar.Sum(k => k.Oran);

            var cift = new XRControlStyle { Name = "CiftSatir", BackColor = Color.FromArgb(246, 245, 255) };
            r.StyleSheet.Add(cift);

            // --- rapor başlığı
            var rh = new ReportHeaderBand();
            var lblFirma = Etiket("TEKNİK SERVİS VE ÜRÜN TAKİP SİSTEMİ", 0, 0, genislik, 18, 8f, DXFontStyle.Bold, Mor);
            var lblBaslik = Etiket(baslik, 0, 18, genislik, 32, 17f, DXFontStyle.Bold, Lacivert);
            int satir = Math.Max(1, (altBaslik ?? "").Split('\n').Length);
            var lblAlt = Etiket((altBaslik ?? "") + (string.IsNullOrEmpty(altBaslik) ? "" : "\n") + "Oluşturma: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                                0, 52, genislik, 17 * (satir + 1), 8.5f, DXFontStyle.Regular, Color.FromArgb(110, 115, 140));
            lblAlt.Multiline = true;
            var cizgi = new XRLine { LocationF = new PointF(0, lblAlt.BottomF + 6), SizeF = new SizeF(genislik, 4), ForeColor = Mor, LineWidth = 2 };
            rh.Controls.AddRange(new XRControl[] { lblFirma, lblBaslik, lblAlt, cizgi });
            rh.HeightF = cizgi.BottomF + 10;

            // --- sütun başlıkları (her sayfada)
            var ph = new PageHeaderBand { HeightF = 26 };
            var tBaslik = Tablo(genislik, 26);
            var trBaslik = new XRTableRow();
            foreach (var k in kolonlar)
            {
                var c = Hucre(k, genislik / oranToplam * k.Oran);
                c.Text = k.Baslik;
                c.BackColor = Lacivert; c.ForeColor = Color.White;
                c.Font = new DXFont("Segoe UI", 8.5f, DXFontStyle.Bold);
                trBaslik.Cells.Add(c);
            }
            tBaslik.Rows.Add(trBaslik); tBaslik.EndInit();
            ph.Controls.Add(tBaslik);

            // --- veri satırları
            var detay = new DetailBand { HeightF = 22 };
            var tVeri = Tablo(genislik, 22);
            var trVeri = new XRTableRow { EvenStyleName = "CiftSatir" };
            foreach (var k in kolonlar)
            {
                var c = Hucre(k, genislik / oranToplam * k.Oran);
                c.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "[" + k.Alan + "]"));
                if (k.Bicim != null) c.TextFormatString = "{0:" + (k.Bicim == "d" ? "dd.MM.yyyy" : k.Bicim) + "}";
                c.Borders = BorderSide.Bottom; c.BorderColor = Cizgi;
                trVeri.Cells.Add(c);
            }
            tVeri.Rows.Add(trVeri); tVeri.EndInit();
            detay.Controls.Add(tVeri);

            // --- toplam satırı
            var rf = new ReportFooterBand { HeightF = 34 };
            var tToplam = Tablo(genislik, 26);
            tToplam.LocationF = new PointF(0, 6);
            var trToplam = new XRTableRow();
            for (int i = 0; i < kolonlar.Count; i++)
            {
                var k = kolonlar[i];
                var c = Hucre(k, genislik / oranToplam * k.Oran);
                c.Font = new DXFont("Segoe UI", 8.5f, DXFontStyle.Bold);
                c.Borders = BorderSide.Top; c.BorderColor = Mor; c.BorderWidth = 2;
                if (i == 0)
                {
                    c.Summary = new XRSummary { Running = SummaryRunning.Report };
                    c.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "sumCount([" + k.Alan + "])"));
                    c.TextFormatString = "Toplam {0} kayıt";
                    c.TextAlignment = TextAlignment.MiddleLeft;
                    c.WordWrap = false;
                }
                else if (k.Toplam)
                {
                    c.Summary = new XRSummary { Running = SummaryRunning.Report };
                    c.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "sumSum([" + k.Alan + "])"));
                    c.TextFormatString = "{0:" + (k.Bicim ?? "n0") + "}";
                    c.ForeColor = Mor;
                }
                trToplam.Cells.Add(c);
            }
            tToplam.Rows.Add(trToplam); tToplam.EndInit();
            rf.Controls.Add(tToplam);

            // --- sayfa altı
            var pf = new PageFooterBand { HeightF = 28 };
            pf.Controls.Add(Etiket("Teknik Servis Takip Sistemi  •  " + baslik, 0, 6, genislik * 0.7f, 18, 7.5f, DXFontStyle.Regular, Color.Gray));
            var sayfa = new XRPageInfo
            {
                LocationF = new PointF(genislik * 0.7f, 6), SizeF = new SizeF(genislik * 0.3f, 18),
                PageInfo = PageInfo.NumberOfTotal, TextFormatString = "Sayfa {0} / {1}",
                TextAlignment = TextAlignment.MiddleRight, ForeColor = Color.Gray, Font = new DXFont("Segoe UI", 7.5f)
            };
            pf.Controls.Add(sayfa);

            r.Bands.AddRange(new Band[] { rh, ph, detay, rf, pf });
            return r;
        }

        private static XRLabel Etiket(string metin, float x, float y, float w, float h, float boyut, DXFontStyle stil, Color renk) =>
            new XRLabel
            {
                Text = metin, LocationF = new PointF(x, y), SizeF = new SizeF(w, h),
                Font = new DXFont("Segoe UI", boyut, stil), ForeColor = renk, Padding = new PaddingInfo(2, 2, 0, 0)
            };

        private static XRTable Tablo(float genislik, float yukseklik)
        {
            var t = new XRTable { LocationF = new PointF(0, 0), SizeF = new SizeF(genislik, yukseklik) };
            t.BeginInit();
            return t;
        }

        private static XRTableCell Hucre(RaporKolonu k, float genislik)
        {
            bool sag = k.Bicim == "c2" || k.Bicim == "n0" || k.Bicim == "n2";
            return new XRTableCell
            {
                WidthF = genislik, Padding = new PaddingInfo(5, 5, 0, 0),
                TextAlignment = sag ? TextAlignment.MiddleRight : TextAlignment.MiddleLeft
            };
        }
    }
}
