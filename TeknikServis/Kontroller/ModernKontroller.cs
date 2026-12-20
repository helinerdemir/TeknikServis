using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Kontroller
{
    /// <summary>Özel çizilen kontroller için ortak yardımcılar (yuvarlak köşe, ikon yazı tipi).</summary>
    public static class Ciz
    {
        // Windows'un ikon yazı tipi (Segoe MDL2 Assets): her ikon bir karakterdir, istenen renkte çizilebilir
        public static readonly string IkonFontAdi =
            Array.Exists(new System.Drawing.Text.InstalledFontCollection().Families, f => f.Name == "Segoe Fluent Icons")
                ? "Segoe Fluent Icons" : "Segoe MDL2 Assets";

        public static Font IkonFont(float boyut) => new Font(IkonFontAdi, boyut);

        public static GraphicsPath Yuvarlak(RectangleF r, float yaricap)
        {
            float d = yaricap * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Kalite(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        }
    }

    /// <summary>Segoe MDL2 ikon kodları.</summary>
    public static class Ik
    {
        public const string Menu = "\uE700";
        public const string Ev = "", Tamir = "", Ekle = "", Liste = "", Qr = "",
            Kutu = "", Etiket = "", Kisiler = "", Kisi = "", Grup = "",
            Sepet = "", Belge = "", Para = "", Grafik = "", Zil = "",
            Not = "", Mail = "", Mesaj = "", Ampul = "", Ara = "",
            Ayar = "", Uyari = "", Tamam = "", Saat = "", Ok = "",
            Bilgi = "", Cihaz = "", Takvim = "";
    }

    /// <summary>Sol menü butonu: ikon + metin, seçiliyken mor yuvarlak zemin, isteğe bağlı kırmızı rozet.</summary>
    public class NavButon : Control
    {
        private bool uzerinde, secili;
        public string Ikon { get; set; }
        public int Rozet { get; set; }
        public bool Secili { get { return secili; } set { secili = value; Invalidate(); } }
        /// <summary>Menü daraltıldığında sadece ikon çizilir.</summary>
        public bool Dar { get; set; }

        public NavButon()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Height = 40; Cursor = Cursors.Hand; BackColor = Renk.Lacivert; ForeColor = Color.White;
            Font = new Font("Segoe UI", 10.5F);
        }

        protected override void OnMouseEnter(EventArgs e) { uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { uzerinde = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; Ciz.Kalite(g);
            g.Clear(BackColor);
            var r = Dar ? new RectangleF(8, 2, Width - 16, Height - 4) : new RectangleF(10, 2, Width - 20, Height - 4);
            if (Dar)
            {
                if (secili || uzerinde)
                    using (var p = Ciz.Yuvarlak(r, 8))
                    using (var b = secili ? (Brush)new LinearGradientBrush(r, Renk.Mor, Renk.MorKoyu, 0f) : new SolidBrush(Renk.LacivertHover))
                        g.FillPath(b, p);
                using (var f = Ciz.IkonFont(14))
                    TextRenderer.DrawText(g, Ikon ?? "", f, new Rectangle(0, 0, Width, Height), ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
                if (Rozet > 0)
                    using (var b = new SolidBrush(Renk.Kirmizi)) g.FillEllipse(b, Width - 22, 6, 9, 9);
                return;
            }
            if (secili || uzerinde)
                using (var p = Ciz.Yuvarlak(r, 8))
                using (var b = secili ? (Brush)new LinearGradientBrush(r, Renk.Mor, Renk.MorKoyu, 0f) : new SolidBrush(Renk.LacivertHover))
                    g.FillPath(b, p);
            using (var f = Ciz.IkonFont(13))
                TextRenderer.DrawText(g, Ikon ?? "", f, new Rectangle(22, 0, 28, Height), ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            using (var f = new Font(Font, secili ? FontStyle.Bold : FontStyle.Regular))
                TextRenderer.DrawText(g, Text, f, new Rectangle(58, 0, Width - 100, Height), ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            if (Rozet > 0)
            {
                var rr = new RectangleF(Width - 46, Height / 2f - 10, 20, 20);
                using (var b = new SolidBrush(Renk.Kirmizi)) g.FillEllipse(b, rr);
                using (var f = new Font("Segoe UI Semibold", 8F))
                    TextRenderer.DrawText(g, Rozet.ToString(), f, Rectangle.Round(rr), Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }

    /// <summary>Renk geçişli özet kartı (Toplam Servis, Devam Eden ...).</summary>
    public class GradyanKart : Control
    {
        public string Baslik { get; set; }
        public string Deger { get; set; }
        public string AltMetin { get; set; }
        public string Ikon { get; set; }
        public Color Renk1 { get; set; }
        public Color Renk2 { get; set; }

        public GradyanKart()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Height = 100; Margin = new Padding(8); Renk1 = Renk.Mor; Renk2 = Renk.MorKoyu;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; Ciz.Kalite(g);
            g.Clear(Parent?.BackColor ?? Renk.Zemin);
            var r = new RectangleF(0, 0, Width - 1, Height - 1);
            using (var p = Ciz.Yuvarlak(r, 14))
            using (var b = new LinearGradientBrush(r, Renk1, Renk2, 20f))
                g.FillPath(b, p);
            // dekoratif yarı saydam daire
            using (var b = new SolidBrush(Color.FromArgb(28, Color.White)))
                g.FillEllipse(b, Width - 110, Height - 60, 160, 120);
            var ik = new RectangleF(18, Height / 2f - 30, 60, 60);
            using (var p = Ciz.Yuvarlak(ik, 12))
            using (var b = new SolidBrush(Color.FromArgb(55, Color.White)))
                g.FillPath(b, p);
            using (var f = Ciz.IkonFont(22))
                TextRenderer.DrawText(g, Ikon ?? "", f, Rectangle.Round(ik), Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            using (var f = new Font("Segoe UI Semibold", 11F))
                TextRenderer.DrawText(g, Baslik, f, new Point(92, 12), Color.White);
            using (var f = new Font("Segoe UI Semibold", 22F))
                TextRenderer.DrawText(g, Deger, f, new Point(88, 32), Color.White);
            if (!string.IsNullOrEmpty(AltMetin))
                using (var f = new Font("Segoe UI", 8.5F))
                    TextRenderer.DrawText(g, AltMetin, f, new Rectangle(92, Height - 26, Width - 100, 18), Color.FromArgb(235, Color.White), TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Beyaz, yuvarlak köşeli içerik kartı: üstte ikon + başlık, altında içerik.</summary>
    public class BeyazKart : Panel
    {
        private string ikon;
        public string Ikon { get { return ikon; } set { ikon = value; Invalidate(); } }
        public string SagLink { get; set; }
        public event EventHandler SagLinkTiklandi;

        public BeyazKart()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Padding = new Padding(16, 52, 16, 14); Margin = new Padding(8); BackColor = Renk.Zemin;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (!string.IsNullOrEmpty(SagLink) && e.Y < 46 && e.X > Width - 160) SagLinkTiklandi?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; Ciz.Kalite(g);
            g.Clear(BackColor);
            var r = new RectangleF(0, 0, Width - 1, Height - 1);
            using (var p = Ciz.Yuvarlak(r, 14))
            {
                g.FillPath(Brushes.White, p);
                using (var kalem = new Pen(Renk.Kenar)) g.DrawPath(kalem, p);
            }
            using (var f = Ciz.IkonFont(15))
                TextRenderer.DrawText(g, Ikon ?? "", f, new Rectangle(16, 12, 28, 28), Renk.Mor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            using (var f = new Font("Segoe UI Semibold", 12.5F))
                TextRenderer.DrawText(g, Text, f, new Point(48, 13), Renk.Yazi);
            if (!string.IsNullOrEmpty(SagLink))
                using (var f = new Font("Segoe UI Semibold", 9.5F))
                    TextRenderer.DrawText(g, SagLink + "  →", f, new Rectangle(Width - 170, 14, 154, 24), Renk.Mor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        }
    }

    /// <summary>Hızlı işlem butonu (ikon + metin). Birincil buton mor, diğerleri açık gri.</summary>
    public class HizliButon : Control
    {
        private bool uzerinde;
        public string Ikon { get; set; }
        public bool Birincil { get; set; }

        public HizliButon()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.StandardClick | ControlStyles.StandardDoubleClick | ControlStyles.Selectable, false);
            Cursor = Cursors.Hand; Margin = new Padding(5); Font = new Font("Segoe UI Semibold", 10F);
        }

        // Tıklama, fare bırakıldığında doğrudan üretilir (odak/doğrulama yüzünden kaçmasın diye).
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left && ClientRectangle.Contains(e.Location)) OnClick(EventArgs.Empty);
        }

        protected override void OnMouseEnter(EventArgs e) { uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { uzerinde = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; Ciz.Kalite(g);
            g.Clear(Parent?.BackColor ?? Color.White);
            var r = new RectangleF(0, 0, Width - 1, Height - 1);
            Color zemin = Birincil ? (uzerinde ? Renk.MorKoyu : Renk.Mor) : (uzerinde ? Renk.MorAcik : Color.FromArgb(243, 244, 249));
            Color yazi = Birincil ? Color.White : Renk.Yazi;
            using (var p = Ciz.Yuvarlak(r, 10))
            using (var b = new SolidBrush(zemin))
                g.FillPath(b, p);
            using (var f = Ciz.IkonFont(15))
                TextRenderer.DrawText(g, Ikon ?? "", f, new Rectangle(10, 0, 34, Height), Birincil ? Color.White : Renk.Yazi, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(48, 0, Width - 54, Height), yazi, TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }
    }

    /// <summary>Bildirim satırı: renkli yuvarlak ikon + mesaj + zaman.</summary>
    public class BildirimSatiri : Control
    {
        public string Ikon { get; set; }
        public Color IkonRenk { get; set; }
        public string Zaman { get; set; }

        public BildirimSatiri()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Height = 56; Dock = DockStyle.Top; IkonRenk = Renk.Mor;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; Ciz.Kalite(g);
            g.Clear(Color.White);
            var c = new RectangleF(2, 10, 34, 34);
            using (var b = new SolidBrush(Color.FromArgb(35, IkonRenk))) g.FillEllipse(b, c);
            using (var f = Ciz.IkonFont(12))
                TextRenderer.DrawText(g, Ikon ?? "", f, Rectangle.Round(c), IkonRenk, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            using (var f = new Font("Segoe UI", 9.75F))
                TextRenderer.DrawText(g, Text, f, new Rectangle(46, 8, Width - 50, 22), Renk.Yazi, TextFormatFlags.EndEllipsis);
            using (var f = new Font("Segoe UI", 8.5F))
                TextRenderer.DrawText(g, Zaman, f, new Point(46, 30), Renk.SoluYazi);
            using (var kalem = new Pen(Renk.Kenar)) g.DrawLine(kalem, 46, Height - 1, Width, Height - 1);
        }
    }

    /// <summary>Mor geçişli "AI Servis Asistanı" tanıtım kartı (tıklanabilir).</summary>
    public class AiBanner : Control
    {
        public AiBanner()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand; Height = 92; Margin = new Padding(8);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; Ciz.Kalite(g);
            g.Clear(Parent?.BackColor ?? Renk.Zemin);
            var r = new RectangleF(0, 0, Width - 1, Height - 1);
            using (var p = Ciz.Yuvarlak(r, 14))
            using (var b = new LinearGradientBrush(r, Renk.MorKoyu, Color.FromArgb(140, 90, 255), 0f))
                g.FillPath(b, p);
            var ik = new RectangleF(16, Height / 2f - 27, 54, 54);
            using (var b = new SolidBrush(Color.FromArgb(60, Color.White))) g.FillEllipse(b, ik);
            using (var f = Ciz.IkonFont(22))
                TextRenderer.DrawText(g, Ik.Ampul, f, Rectangle.Round(ik), Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            using (var f = new Font("Segoe UI Semibold", 12F))
                TextRenderer.DrawText(g, "AI Servis Asistanı", f, new Point(82, 14), Color.White);
            using (var f = new Font("Segoe UI", 9F))
                TextRenderer.DrawText(g, "Arıza tespiti, çözüm önerisi ve servis süreci hakkında hızlı destek al.", f,
                    new Rectangle(82, 38, Width - 140, 44), Color.FromArgb(230, Color.White), TextFormatFlags.WordBreak);
            var ok = new RectangleF(Width - 48, Height / 2f - 16, 32, 32);
            using (var b = new SolidBrush(Color.FromArgb(70, Color.White))) g.FillEllipse(b, ok);
            using (var f = Ciz.IkonFont(11))
                TextRenderer.DrawText(g, Ik.Ok, f, Rectangle.Round(ok), Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
