using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using TeknikServis.Kontroller;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Ana pencere: solda lacivert menü, üstte arama + AI Asistan + bildirim + kullanıcı çubuğu,
    /// ortada modül formlarının gömülü gösterildiği içerik alanı.
    /// </summary>
    public partial class FrmAnaForm : XtraForm
    {
        private Panel pnlSol, pnlMenu, pnlUst, pnlIcerik;
        private TextEdit txtAra;
        private NavButon navBildirim;
        private readonly List<NavButon> navlar = new List<NavButon>();
        private readonly List<Form> acikFormlar = new List<Form>();
        private int menuY;
        private bool menuDar;
        private Label logoYazi;
        private readonly List<Label> basliklar = new List<Label>();
        private readonly ToolTip ipucu = new ToolTip();
        private const int GenisMenu = 250, DarMenu = 68;

        public FrmAnaForm()
        {
            InitializeComponent();
            ArayuzOlustur();
        }

        // ------------------------------------------------------------------ arayüz
        private void ArayuzOlustur()
        {
            pnlIcerik = new Panel { Dock = DockStyle.Fill, BackColor = Renk.Zemin };
            pnlUst = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.White };
            pnlUst.Paint += (s, e) => { using (var p = new Pen(Renk.Kenar)) e.Graphics.DrawLine(p, 0, pnlUst.Height - 1, pnlUst.Width, pnlUst.Height - 1); };
            pnlSol = new Panel { Dock = DockStyle.Left, Width = 250, BackColor = Renk.Lacivert };
            pnlMenu = new Panel { Location = new Point(0, 0), Width = 250, BackColor = Renk.Lacivert };
            pnlSol.Controls.Add(pnlMenu);

            // --- logo
            var logo = new Label { Location = new Point(18, 18), Size = new Size(44, 44), Font = Ciz.IkonFont(24), ForeColor = Color.FromArgb(160, 140, 255), Text = Ik.Tamir, TextAlign = ContentAlignment.MiddleCenter };
            logoYazi = new Label { Location = new Point(66, 16), Size = new Size(170, 50), Font = new Font("Segoe UI Semibold", 12.5F), ForeColor = Color.White, Text = "Teknik Servis\nTakip Sistemi" };
            pnlMenu.Controls.Add(logo); pnlMenu.Controls.Add(logoYazi);
            menuY = 82;

            NavEkle(Ik.Ev, "Ana Sayfa", "panel");
            Baslik("SERVİS");
            NavEkle(Ik.Ekle, "Yeni Servis Kaydı", "arizaKabul");
            NavEkle(Ik.Tamir, "Servis Kayıtları", "servisKayitlari");
            NavEkle(Ik.Qr, "QR Kod", "qrKod");
            Baslik("KAYITLAR");
            NavEkle(Ik.Cihaz, "Ürün ve Cihazlar", "urunler");
            NavEkle(Ik.Etiket, "Kategoriler", "kategoriler");
            NavEkle(Ik.Kisiler, "Müşteriler", "cariler");
            NavEkle(Ik.Kisi, "Personeller", "personeller");
            NavEkle(Ik.Grup, "Departmanlar", "departmanlar");
            Baslik("SATIŞ VE RAPOR");
            NavEkle(Ik.Sepet, "Satışlar", "satislar");
            NavEkle(Ik.Belge, "Faturalar", "faturalar");
            NavEkle(Ik.Para, "Giderler", "giderler");
            NavEkle(Ik.Grafik, "Raporlar", "raporlar");
            navBildirim = NavEkle(Ik.Zil, "Bildirimler", "bildirimler");
            NavEkle(Ik.Not, "Notlarım", "notlar");
            Baslik("MODÜLLER");
            NavEkle(Ik.Mail, "E-Posta (Mail)", "mail");
            NavEkle(Ik.Mesaj, "SMS Gönderimi", "sms");
            NavEkle(Ik.Ampul, "AI Asistanı", "aiAsistan");
            pnlMenu.Height = menuY + 16;
            pnlSol.MouseWheel += MenuKaydir;
            pnlMenu.MouseWheel += MenuKaydir;

            // --- üst çubuk: arama
            var btnMenu = new Label { Location = new Point(16, 14), Size = new Size(36, 36), Font = Ciz.IkonFont(14), ForeColor = Renk.Yazi, Text = Ik.Menu, TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand };
            ipucu.SetToolTip(btnMenu, "Menüyü daralt / genişlet");
            btnMenu.MouseUp += (s, e) => { if (e.Button == MouseButtons.Left) MenuDaralt(!menuDar); };
            pnlUst.Controls.Add(btnMenu);
            var araIkon = new Label { Location = new Point(64, 20), Size = new Size(24, 24), Font = Ciz.IkonFont(12), ForeColor = Renk.SoluYazi, Text = Ik.Ara, TextAlign = ContentAlignment.MiddleCenter };
            txtAra = new TextEdit { Location = new Point(92, 17), Size = new Size(420, 30) };
            txtAra.Properties.NullValuePrompt = "Servis No, Müşteri, Cihaz veya Arıza ara...  (Enter)";
            txtAra.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            txtAra.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Ara(); } };
            pnlUst.Controls.Add(araIkon); pnlUst.Controls.Add(txtAra);

            // --- üst çubuk: sağ taraf
            var btnAi = new HizliButon { Text = "AI Asistan", Ikon = Ik.Ampul, Birincil = true, Size = new Size(150, 40), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnAi.Click += (s, e) => Ac("aiAsistan");
            var zil = new Label { Size = new Size(36, 36), Font = Ciz.IkonFont(15), ForeColor = Renk.Yazi, Text = Ik.Zil, TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            zil.MouseUp += (s, e) => { if (e.Button == MouseButtons.Left) Ac("bildirimler"); };
            var avatar = new Label { Size = new Size(40, 40), Font = new Font("Segoe UI Semibold", 11F), ForeColor = Color.White, BackColor = Renk.Mor, TextAlign = ContentAlignment.MiddleCenter, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            var kullanici = new Label { Size = new Size(160, 40), Font = new Font("Segoe UI Semibold", 10F), ForeColor = Renk.Yazi, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            string ad = string.IsNullOrEmpty(Oturum.KullaniciAdi) ? "Yönetici" : Oturum.KullaniciAdi;
            avatar.Text = ad.Substring(0, 1).ToUpper();
            kullanici.Text = char.ToUpper(ad[0]) + ad.Substring(1) + "\nSistem Yöneticisi";
            pnlUst.Controls.AddRange(new Control[] { btnAi, zil, avatar, kullanici });
            pnlUst.Resize += (s, e) =>
            {
                int x = pnlUst.Width - 175;
                kullanici.Location = new Point(x, 12);
                avatar.Location = new Point(x - 50, 12);
                zil.Location = new Point(x - 100, 14);
                btnAi.Location = new Point(x - 270, 12);
            };
            // yuvarlak avatar
            var daire = new System.Drawing.Drawing2D.GraphicsPath();
            daire.AddEllipse(0, 0, avatar.Width, avatar.Height);
            avatar.Region = new Region(daire);

            Controls.Add(pnlIcerik);
            Controls.Add(pnlUst);
            Controls.Add(pnlSol);
            try { if (System.IO.File.Exists(MenuAyarDosyasi) && System.IO.File.ReadAllText(MenuAyarDosyasi).Trim() == "1") MenuDaralt(true); } catch { }
        }

        private NavButon NavEkle(string ikon, string metin, string anahtar)
        {
            var b = new NavButon { Ikon = ikon, Text = metin, Tag = anahtar, Location = new Point(0, menuY), Width = 250 };
            b.Click += (s, e) => { SeciliYap(b); Ac(anahtar); };
            b.MouseWheel += MenuKaydir;
            pnlMenu.Controls.Add(b);
            navlar.Add(b);
            menuY += 42;
            return b;
        }

        private void Baslik(string metin)
        {
            var l = new Label
            {
                Text = metin, Location = new Point(24, menuY + 8), Size = new Size(200, 20),
                Font = new Font("Segoe UI Semibold", 8.25F), ForeColor = Color.FromArgb(130, 136, 180)
            };
            basliklar.Add(l);
            pnlMenu.Controls.Add(l);
            menuY += 32;
        }

        // Menü tercihi gizli bilgi olmadığı için düz metin dosyada tutulur
        private static readonly string MenuAyarDosyasi = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TeknikServis", "menu.txt");

        /// <summary>Sol menüyü daraltır (sadece ikonlar) veya genişletir; içerik alanı ve tablolar genişler. Tercih hatırlanır.</summary>
        private void MenuDaralt(bool dar)
        {
            menuDar = dar;
            int w = dar ? DarMenu : GenisMenu;
            SuspendLayout();
            pnlSol.Width = w;
            pnlMenu.Width = w;
            logoYazi.Visible = !dar;
            foreach (var l in basliklar) l.Visible = !dar;
            foreach (var n in navlar)
            {
                n.Dar = dar;
                n.Width = w;
                ipucu.SetToolTip(n, dar ? n.Text : null);
                n.Invalidate();
            }
            ResumeLayout(true);
            try
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(MenuAyarDosyasi));
                System.IO.File.WriteAllText(MenuAyarDosyasi, dar ? "1" : "0");
            }
            catch { /* tercih kaydedilemezse menü yine çalışır */ }
        }

        // Menü ekrana sığmazsa fare tekerleğiyle yukarı/aşağı kaydırılır (kaydırma çubuğu görünmez)
        private void MenuKaydir(object sender, MouseEventArgs e)
        {
            int enAz = Math.Min(0, pnlSol.Height - pnlMenu.Height);
            pnlMenu.Top = Math.Max(enAz, Math.Min(0, pnlMenu.Top + e.Delta / 3));
        }

        private void SeciliYap(NavButon secilen)
        {
            foreach (var n in navlar) n.Secili = n == secilen;
        }

        private void FrmAnaForm_Load(object sender, EventArgs e)
        {
            SeciliYap(navlar[0]);
            Ac("panel");
            BildirimSayisiniGuncelle();
        }

        public void BildirimSayisiniGuncelle()
        {
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    DateTime sinir = DateTime.Today.AddDays(-FrmGosterge.GecikmeGun);
                    int geciken = db.TBLURUNKABUL.Count(k => k.GELISTARIH < sinir && FrmGosterge.DevamDurumlari.Contains(k.DURUM));
                    int kritik = db.TBLURUN.Count(u => u.STOK <= FrmUrunler.KritikStok);
                    int mesaj = db.TBLMESAJ.Count(m => m.OKUNDU != true);
                    navBildirim.Rozet = geciken + kritik + mesaj;
                    navBildirim.Invalidate();
                }
            }
            catch { }
        }

        // ------------------------------------------------------------------ gezinme
        /// <summary>Modül formunu içerik alanına gömer. Aynı form daha önce açıldıysa yenisi oluşturulmaz.</summary>
        public T FormAc<T>() where T : Form, new()
        {
            T form = acikFormlar.OfType<T>().FirstOrDefault();
            if (form == null || form.IsDisposed)
            {
                form = new T { TopLevel = false, FormBorderStyle = FormBorderStyle.None, Dock = DockStyle.Fill };
                acikFormlar.Add(form);
                pnlIcerik.Controls.Add(form);
                form.Show();
            }
            form.BringToFront();
            Text = form.Text + " - Teknik Servis Takip Sistemi";
            return form;
        }

        public void Ac(string anahtar)
        {
            var nav = navlar.FirstOrDefault(n => (string)n.Tag == anahtar);
            if (nav != null) SeciliYap(nav);
            switch (anahtar)
            {
                case "panel": FormAc<FrmGosterge>().Yenile(); BildirimSayisiniGuncelle(); break;
                case "notlar": FormAc<FrmNotlar>(); break;
                case "arizaKabul": FormAc<FrmServisKayitlari>().Temizle(); break;
                case "servisKayitlari": FormAc<FrmServisListesi>().Listele(); break;
                case "qrKod":
                    using (var qr = new FrmQrKod()) qr.ShowDialog(this);
                    break;
                case "urunler": FormAc<FrmUrunler>(); break;
                case "urunEkle": FormAc<FrmUrunler>().Temizle(); break;
                case "kategoriler": FormAc<FrmKategoriler>(); break;
                case "cariler": FormAc<FrmCariler>(); break;
                case "personeller": FormAc<FrmPersoneller>(); break;
                case "departmanlar": FormAc<FrmDepartmanlar>(); break;
                case "aiAsistan": FormAc<FrmAiAsistan>(); break;
                case "satislar": FormAc<FrmSatislar>(); break;
                case "faturalar": FormAc<FrmFaturalar>(); break;
                case "giderler": FormAc<FrmGiderler>(); break;
                case "raporlar": FormAc<FrmRaporlar>(); break;
                case "bildirimler": FormAc<FrmBildirimler>().Yenile(); BildirimSayisiniGuncelle(); break;
                case "mail": FormAc<FrmMail>(); break;
                case "sms": FormAc<FrmSms>(); break;
                // Diğer modüller sonraki aşamalarda buraya bağlanacak
                default:
                    Gorunum.Bilgi("Bu modül sonraki aşamada eklenecek.");
                    break;
            }
        }

        /// <summary>Mail ekranını açar ve alıcı/konuyu doldurur.</summary>
        public void MailYaz(string alici, string konu)
        {
            Ac("mail");
            FormAc<FrmMail>().Hazirla(alici, konu);
        }

        /// <summary>Servis kaydı için mail veya SMS ekranını şablonla açar.</summary>
        public void MusteriyeBildir(int islemId, bool sms)
        {
            if (sms) { Ac("sms"); FormAc<FrmSms>().ServisSec(islemId); }
            else { Ac("mail"); FormAc<FrmMail>().ServisSec(islemId); }
        }

        /// <summary>Faturalar ekranından çağrılır: Raporlar ekranını açar ve faturayı yazdırmaya hazırlar.</summary>
        public void FaturaYazdir(int faturaId)
        {
            Ac("raporlar");
            FormAc<FrmRaporlar>().FaturaSec(faturaId);
        }

        private void Ara()
        {
            string metin = txtAra.Text.Trim();
            if (metin.Length == 0) return;
            FormAc<FrmServisListesi>().Ara(metin);
            SeciliYap(navlar.First(n => (string)n.Tag == "servisKayitlari"));
        }
    }
}
