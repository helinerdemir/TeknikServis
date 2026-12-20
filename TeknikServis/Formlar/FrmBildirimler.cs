using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Bildirim merkezi: sistem uyarıları (geciken servis, kritik stok), web sitesinden gelen mesajlar (TBLMESAJ)
    /// ve mail/SMS gönderim geçmişi (TBLBILDIRIM).
    /// </summary>
    public partial class FrmBildirimler : XtraForm
    {
        private XtraTabControl tab;
        private XtraTabPage tabUyari, tabMesaj, tabGecmis;
        private GridView vUyari, vMesaj, vGecmis;
        private GridControl gUyari, gMesaj, gGecmis;
        private MemoEdit memoMesaj;

        public FrmBildirimler()
        {
            InitializeComponent();
            ArayuzOlustur();
        }

        private FrmAnaForm Ana => ParentForm as FrmAnaForm;

        private void ArayuzOlustur()
        {
            tab = new XtraTabControl { Dock = DockStyle.Fill };
            tabUyari = new XtraTabPage { Text = "Sistem Uyarıları" };
            tabMesaj = new XtraTabPage { Text = "Gelen Mesajlar (Web Sitesi)" };
            tabGecmis = new XtraTabPage { Text = "Mail / SMS Geçmişi" };
            tab.TabPages.AddRange(new[] { tabUyari, tabMesaj, tabGecmis });

            gUyari = Izgara(out vUyari);
            vUyari.RowCellStyle += (s, e) =>
            {
                if (e.Column.FieldName == "TUR")
                    e.Appearance.ForeColor = Convert.ToString(e.CellValue) == "Kritik Stok" ? Renk.Amber : Renk.Kirmizi;
            };
            vUyari.DoubleClick += (s, e) =>
            {
                string tur = Convert.ToString(vUyari.GetFocusedRowCellValue("TUR"));
                Ana?.Ac(tur == "Kritik Stok" ? "urunler" : "servisKayitlari");
            };
            var ipucu = new LabelControl { Dock = DockStyle.Top, Text = "  Çift tıklayarak ilgili kayda gidebilirsiniz.", Padding = new System.Windows.Forms.Padding(4) };
            ipucu.Appearance.ForeColor = Renk.SoluYazi;
            tabUyari.Controls.Add(gUyari); tabUyari.Controls.Add(ipucu);

            gMesaj = Izgara(out vMesaj);
            vMesaj.RowStyle += (s, e) =>
            {
                if (e.RowHandle >= 0 && Convert.ToString(vMesaj.GetRowCellValue(e.RowHandle, "DURUM")) == "Yeni")
                    e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
            };
            vMesaj.FocusedRowChanged += (s, e) => MesajGoster();
            vMesaj.RowClick += (s, e) => MesajGoster();
            var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 200 };
            memoMesaj = new MemoEdit { Dock = DockStyle.Fill };
            memoMesaj.Properties.ReadOnly = true;
            var butonlar = new PanelControl { Dock = DockStyle.Right, Width = 190 };
            int y = 10;
            butonlar.Controls.Add(Buton("Okundu İşaretle", ref y, (s, e) => Okundu()));
            butonlar.Controls.Add(Buton("E-posta ile Yanıtla", ref y, (s, e) => Yanitla()));
            butonlar.Controls.Add(Buton("Mesajı Sil", ref y, (s, e) => MesajSil()));
            alt.Controls.Add(memoMesaj); alt.Controls.Add(butonlar);
            tabMesaj.Controls.Add(gMesaj); tabMesaj.Controls.Add(alt);

            gGecmis = Izgara(out vGecmis);
            vGecmis.RowCellStyle += (s, e) =>
            {
                if (e.Column.FieldName == "DURUM")
                    e.Appearance.ForeColor = Convert.ToString(e.CellValue) == "Gönderildi" ? Renk.Yesil : Renk.Kirmizi;
            };
            tabGecmis.Controls.Add(gGecmis);
            Controls.Add(tab);
        }

        private static GridControl Izgara(out GridView v)
        {
            var g = new GridControl { Dock = DockStyle.Fill };
            v = new GridView(g);
            g.MainView = v;
            Gorunum.GridAyarla(v);
            return g;
        }

        private static SimpleButton Buton(string metin, ref int y, EventHandler tikla)
        {
            var b = new SimpleButton { Text = metin, Location = new Point(10, y), Size = new Size(170, 34) };
            b.Click += tikla;
            y += 42;
            return b;
        }

        private void FrmBildirimler_Load(object sender, EventArgs e) { Yenile(); }

        public void Yenile()
        {
            using (var db = new DbTeknikServisEntities())
            {
                DateTime sinir = DateTime.Today.AddDays(-FrmGosterge.GecikmeGun);
                var uyarilar = new List<Uyari>();
                foreach (var k in db.TBLURUNKABUL.Where(k => k.GELISTARIH < sinir && FrmGosterge.DevamDurumlari.Contains(k.DURUM))
                                     .Select(k => new { k.ISLEMID, k.GELISTARIH, k.DURUM, MUSTERI = k.TBLCARI.AD + " " + k.TBLCARI.SOYAD, URUN = k.TBLURUN.AD })
                                     .ToList().OrderBy(k => k.GELISTARIH))
                {
                    int gun = (int)(DateTime.Today - k.GELISTARIH.Value).TotalDays;
                    uyarilar.Add(new Uyari { TUR = "Geciken Servis", KAYIT = "TS-" + k.ISLEMID.ToString("0000"),
                                       ACIKLAMA = k.MUSTERI + " - " + k.URUN + " " + gun + " gündür '" + k.DURUM + "' durumunda.", TARIH = k.GELISTARIH });
                }
                foreach (var u in db.TBLURUN.Where(u => u.STOK <= FrmUrunler.KritikStok).OrderBy(u => u.STOK).ToList())
                    uyarilar.Add(new Uyari { TUR = "Kritik Stok", KAYIT = u.AD, ACIKLAMA = u.MARKA + " " + u.AD + " stokta " + u.STOK + " adet kaldı (sınır " + FrmUrunler.KritikStok + ").", TARIH = null });
                gUyari.DataSource = uyarilar;

                gMesaj.DataSource = db.TBLMESAJ.OrderByDescending(m => m.ID).ToList()
                    .Select(m => new { m.ID, DURUM = m.OKUNDU == true ? "Okundu" : "Yeni", m.TARIH, m.ADSOYAD, m.MAIL, m.KONU, m.MESAJ }).ToList();

                gGecmis.DataSource = db.TBLBILDIRIM.OrderByDescending(b => b.ID).ToList()
                    .Select(b => new { b.TARIH, b.TUR, b.ALICI, b.KONU, DURUM = b.BASARILI == true ? "Gönderildi" : "Hata", b.HATA }).ToList();

                int yeni = db.TBLMESAJ.Count(m => m.OKUNDU != true);
                tabUyari.Text = "Sistem Uyarıları (" + uyarilar.Count + ")";
                tabMesaj.Text = "Gelen Mesajlar (Web Sitesi)" + (yeni > 0 ? " • " + yeni + " yeni" : "");
            }
            Gorunum.Basliklar(vUyari, "TUR", "Tür", "KAYIT", "Kayıt", "ACIKLAMA", "Açıklama", "TARIH", "Geliş Tarihi");
            Gorunum.Basliklar(vMesaj, "DURUM", "Durum", "TARIH", "Tarih", "ADSOYAD", "Gönderen", "MAIL", "E-posta", "KONU", "Konu", "MESAJ", "Mesaj");
            Gorunum.KolonGizle(vMesaj, "ID");
            Gorunum.Basliklar(vGecmis, "TARIH", "Tarih", "TUR", "Tür", "ALICI", "Alıcı", "KONU", "Konu", "DURUM", "Durum", "HATA", "Hata");
            foreach (var v in new[] { vMesaj, vGecmis })
                if (v.Columns["TARIH"] != null) { v.Columns["TARIH"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime; v.Columns["TARIH"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm"; }
            vUyari.BestFitColumns();
            MesajGoster();
        }

        public class Uyari { public string TUR { get; set; } public string KAYIT { get; set; } public string ACIKLAMA { get; set; } public DateTime? TARIH { get; set; } }

        private int? SeciliMesaj
        {
            get { object id = vMesaj.GetFocusedRowCellValue("ID"); return id == null ? (int?)null : Convert.ToInt32(id); }
        }

        private void MesajGoster()
        {
            if (SeciliMesaj == null) { memoMesaj.Text = ""; return; }
            memoMesaj.Text = "Gönderen: " + vMesaj.GetFocusedRowCellValue("ADSOYAD") + " <" + vMesaj.GetFocusedRowCellValue("MAIL") + ">"
                           + Environment.NewLine + "Konu: " + vMesaj.GetFocusedRowCellValue("KONU")
                           + Environment.NewLine + Environment.NewLine + vMesaj.GetFocusedRowCellValue("MESAJ");
        }

        private void Okundu()
        {
            if (SeciliMesaj == null) return;
            using (var db = new DbTeknikServisEntities())
            {
                var m = db.TBLMESAJ.Find(SeciliMesaj.Value);
                if (m != null) { m.OKUNDU = true; db.SaveChanges(); }
            }
            Yenile();
            Ana?.BildirimSayisiniGuncelle();
        }

        private void Yanitla()
        {
            if (SeciliMesaj == null) return;
            string mail = Convert.ToString(vMesaj.GetFocusedRowCellValue("MAIL"));
            string konu = "Ynt: " + vMesaj.GetFocusedRowCellValue("KONU");
            Okundu();
            Ana?.MailYaz(mail, konu);
        }

        private void MesajSil()
        {
            if (SeciliMesaj == null || !Gorunum.Onay("Mesaj silinsin mi?")) return;
            using (var db = new DbTeknikServisEntities())
            {
                db.TBLMESAJ.Remove(db.TBLMESAJ.Find(SeciliMesaj.Value));
                db.SaveChanges();
            }
            Yenile();
            Ana?.BildirimSayisiniGuncelle();
        }
    }
}
