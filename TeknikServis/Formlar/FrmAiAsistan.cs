using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Akıllı Arıza Asistanı. Projenin kendi yapay zekâ modelini (YerelAi: Naive Bayes + TF-IDF) kullanır;
    /// internet veya dış servis gerekmez. Olası nedenleri, çözüm adımlarını, parçaları, süre/maliyet tahminini
    /// ve benzer geçmiş arızaları gösterir. Ayrıca tüm servis kayıtlarını analiz edebilir.
    /// </summary>
    public partial class FrmAiAsistan : XtraForm
    {
        private readonly int? baslangicKaydi;
        private LookUpEdit lkpServis;
        private MemoEdit memoAriza;
        private LabelControl lblUrun, lblSonuc, lblDurum;
        private SimpleButton btnAnaliz, btnGenel, btnAyarlar, btnCozumEkle;
        private MarqueeProgressBarControl progres;
        private XtraScrollableControl scrlSonuc;
        private GridControl gridBenzer;
        private Dictionary<string, object> sonAnaliz;

        public FrmAiAsistan() : this(null) { }

        public FrmAiAsistan(int? islemId)
        {
            InitializeComponent();
            baslangicKaydi = islemId;
            ArayuzOlustur();
        }

        // ------------------------------------------------------------------ arayüz
        private void ArayuzOlustur()
        {
            var sol = new PanelControl { Dock = DockStyle.Left, Width = 400, Padding = new Padding(10) };
            var grpGiris = new GroupControl { Text = "Analiz Edilecek Servis Kaydı", Dock = DockStyle.Fill };
            int y = 36;
            grpGiris.Controls.Add(new LabelControl { Text = "Servis kaydı", Location = new Point(12, y) });
            lkpServis = new LookUpEdit { Location = new Point(12, y + 20), Size = new Size(350, 28) };
            lkpServis.Properties.NullText = "Kayıt seçin veya aşağıya arızayı yazın";
            lkpServis.EditValueChanged += (s, e) => KayitSecildi();
            grpGiris.Controls.Add(lkpServis);
            lblUrun = new LabelControl { Location = new Point(12, y + 54), AutoSizeMode = LabelAutoSizeMode.Vertical, Width = 350 };
            lblUrun.Appearance.ForeColor = Renk.SoluYazi;
            grpGiris.Controls.Add(lblUrun);
            grpGiris.Controls.Add(new LabelControl { Text = "Arıza açıklaması (müşterinin şikâyeti)", Location = new Point(12, y + 96) });
            memoAriza = new MemoEdit { Location = new Point(12, y + 116), Size = new Size(350, 110) };
            grpGiris.Controls.Add(memoAriza);
            btnAnaliz = new SimpleButton { Text = "Arızayı Yapay Zekâ ile Analiz Et", Location = new Point(12, y + 236), Size = new Size(350, 40) };
            btnAnaliz.Appearance.Font = new Font("Segoe UI Semibold", 10F);
            btnAnaliz.ImageOptions.SvgImage = Ikon.Getir("icon builder/business_idea");
            btnAnaliz.Click += BtnAnaliz_Click;
            grpGiris.Controls.Add(btnAnaliz);
            btnGenel = new SimpleButton { Text = "Tüm Servis Kayıtlarını Analiz Et", Location = new Point(12, y + 286), Size = new Size(350, 36) };
            btnGenel.Click += BtnGenel_Click;
            grpGiris.Controls.Add(btnGenel);
            btnAyarlar = new SimpleButton { Text = "Model Nasıl Çalışır?", Location = new Point(12, y + 330), Size = new Size(200, 32) };
            btnAyarlar.Click += (s, e) => ModelBilgisi();
            grpGiris.Controls.Add(btnAyarlar);
            progres = new MarqueeProgressBarControl { Location = new Point(12, y + 374), Size = new Size(350, 14), Visible = false };
            grpGiris.Controls.Add(progres);
            lblDurum = new LabelControl { Location = new Point(12, y + 396), AutoSizeMode = LabelAutoSizeMode.Vertical, Width = 350 };
            lblDurum.Appearance.ForeColor = Renk.SoluYazi;
            grpGiris.Controls.Add(lblDurum);
            sol.Controls.Add(grpGiris);

            var grpSonuc = new GroupControl { Text = "Yapay Zekâ Değerlendirmesi", Dock = DockStyle.Fill };
            scrlSonuc = new XtraScrollableControl { Dock = DockStyle.Fill };
            lblSonuc = new LabelControl { AllowHtmlString = true, AutoSizeMode = LabelAutoSizeMode.Vertical, Location = new Point(12, 10), Width = 600 };
            lblSonuc.Appearance.Font = new Font("Segoe UI", 10.5F);
            lblSonuc.Appearance.ForeColor = Renk.Yazi;
            lblSonuc.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblSonuc.Text = "Soldan bir servis kaydı seçin (veya arızayı yazın) ve <b>Analiz Et</b> butonuna basın.";
            scrlSonuc.Controls.Add(lblSonuc);
            scrlSonuc.Resize += (s, e) => lblSonuc.Width = Math.Max(300, scrlSonuc.ClientSize.Width - 30);
            var pnlAlt = new PanelControl { Dock = DockStyle.Bottom, Height = 50, BorderStyle = BorderStyles.NoBorder };
            btnCozumEkle = new SimpleButton { Text = "Önerilen Çözümü Servis Kaydına Ekle", Location = new Point(10, 8), Size = new Size(300, 34), Enabled = false };
            btnCozumEkle.Click += BtnCozumEkle_Click;
            pnlAlt.Controls.Add(btnCozumEkle);
            grpSonuc.Controls.Add(scrlSonuc);
            grpSonuc.Controls.Add(pnlAlt);

            var grpBenzer = new GroupControl { Text = "Benzer Geçmiş Arızalar (TF-IDF kosinüs benzerliği)", Dock = DockStyle.Bottom, Height = 210 };
            gridBenzer = new GridControl { Dock = DockStyle.Fill, MainView = new GridView() };
            var v = (GridView)gridBenzer.MainView;
            Gorunum.GridAyarla(v);
            v.OptionsFind.AlwaysVisible = false;
            v.OptionsView.ShowGroupPanel = false;
            grpBenzer.Controls.Add(gridBenzer);

            Controls.Add(grpSonuc);
            Controls.Add(grpBenzer);
            Controls.Add(sol);
        }

        private void FrmAiAsistan_Load(object sender, EventArgs e)
        {
            using (var db = new DbTeknikServisEntities())
            {
                lkpServis.Properties.DataSource = db.TBLURUNKABUL.OrderByDescending(k => k.ISLEMID)
                    .Select(k => new { k.ISLEMID, AD = "#" + k.ISLEMID + "  " + k.TBLURUN.AD + "  (" + k.SERINO + ")" }).ToList();
            }
            lkpServis.Properties.DisplayMember = "AD";
            lkpServis.Properties.ValueMember = "ISLEMID";
            lkpServis.Properties.Columns.Clear();
            lkpServis.Properties.Columns.Add(new LookUpColumnInfo("AD", "Servis Kaydı"));
            if (baslangicKaydi != null) lkpServis.EditValue = baslangicKaydi.Value;
            DurumYaz();
        }

        private void DurumYaz()
        {
            var m = ModelOlustur();
            lblDurum.Text = YerelAi.ModelAdi + Environment.NewLine + "Eğitim: " + m.BilgiBankasiOrnek + " bilgi bankası + " + m.KayitOrnek
                          + " servis kaydı  •  " + m.SinifSayisi + " arıza sınıfı  •  " + m.SozlukBuyuklugu + " kelime kökü"
                          + Environment.NewLine + "İnternet gerekmez.";
        }

        /// <summary>Veritabanındaki servis kayıtlarını okuyup modeli eğitir.</summary>
        private static YerelAi ModelOlustur()
        {
            using (var db = new DbTeknikServisEntities())
            {
                var liste = (from k in db.TBLURUNKABUL
                             let d = k.TBLARIZADETAY.Where(a => !a.SORUN.StartsWith("[AI]")).OrderBy(a => a.ARIZAID).FirstOrDefault()
                             select new
                             {
                                 k.ISLEMID, URUN = k.TBLURUN.AD, MARKA = k.TBLURUN.MARKA, KATEGORI = k.TBLURUN.TBLKATEGORI.AD,
                                 k.ARIZA, SORUN = d.SORUN, ISLEMLER = d.ISLEMLER, UCRET = d.NETFIYAT ?? d.ONFIYAT,
                                 k.DURUM, k.GELISTARIH, k.CIKISTARIHI
                             }).ToList();
                return new YerelAi(liste.Select(k => new YerelAi.Kayit
                {
                    ISLEMID = k.ISLEMID, URUN = k.URUN, MARKA = k.MARKA, KATEGORI = k.KATEGORI, ARIZA = k.ARIZA,
                    SORUN = k.SORUN, ISLEMLER = k.ISLEMLER, UCRET = k.UCRET, DURUM = k.DURUM,
                    SURE_GUN = k.CIKISTARIHI != null && k.GELISTARIH != null ? (k.CIKISTARIHI.Value - k.GELISTARIH.Value).TotalDays : (double?)null
                }).ToList());
            }
        }

        private void KayitSecildi()
        {
            if (lkpServis.EditValue == null) return;
            int id = Convert.ToInt32(lkpServis.EditValue);
            using (var db = new DbTeknikServisEntities())
            {
                var k = db.TBLURUNKABUL.Find(id);
                if (k == null) return;
                memoAriza.Text = k.ARIZA;
                lblUrun.Text = k.TBLURUN?.AD + " (" + k.TBLURUN?.MARKA + ")  •  Seri No: " + k.SERINO + "  •  Durum: " + k.DURUM;
            }
        }

        // ------------------------------------------------------------------ arıza analizi
        private void BtnAnaliz_Click(object sender, EventArgs e)
        {
            string ariza = memoAriza.Text.Trim();
            if (ariza.Length < 5) { Gorunum.Uyari("Önce bir servis kaydı seçin veya arıza açıklamasını yazın."); return; }
            int? islemId = lkpServis.EditValue == null ? (int?)null : Convert.ToInt32(lkpServis.EditValue);
            try
            {
                Cursor = Cursors.WaitCursor;
                string urun = "", kategori = "";
                if (islemId != null)
                    using (var db = new DbTeknikServisEntities())
                    {
                        var k = db.TBLURUNKABUL.Find(islemId.Value);
                        urun = k.TBLURUN?.AD; kategori = k.TBLURUN?.TBLKATEGORI?.AD;
                    }

                var model = ModelOlustur();                       // 1) eğitim
                List<YerelAi.Benzer> benzerler;
                sonAnaliz = model.Analiz(ariza, urun, kategori, islemId, out benzerler);   // 2) tahmin + benzerlik

                gridBenzer.DataSource = benzerler;
                Gorunum.Basliklar((GridView)gridBenzer.MainView, "ISLEMID", "No", "URUN", "Ürün", "MARKA", "Marka", "ARIZA", "Şikâyet",
                    "SORUN", "Tespit", "ISLEMLER", "Yapılan İşlem", "BENZERLIK", "Benzerlik %");
                lblSonuc.Text = AnalizHtml(sonAnaliz);
                btnCozumEkle.Enabled = islemId != null && YerelAi.Liste(sonAnaliz, "olasiNedenler").Any();
                Kaydet(islemId, "Arıza analizi: " + ariza, sonAnaliz);
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
            finally { Cursor = Cursors.Default; }
        }

        private string AnalizHtml(Dictionary<string, object> a)
        {
            var h = new StringBuilder();
            string aciliyet = YerelAi.Metin(a, "aciliyet");
            string renk = aciliyet.StartsWith("Y") ? "215,80,70" : aciliyet.StartsWith("O") ? "220,140,20" : "56,158,92";
            h.Append("<size=+2><b>Değerlendirme</b></size><br>").Append(Kacir(YerelAi.Metin(a, "ozet"))).Append("<br><br>");
            h.Append("<b>Aciliyet:</b> <color=" + renk + "><b>" + Kacir(aciliyet) + "</b></color>     ");
            h.Append("<b>Tahmini süre:</b> " + Kacir(YerelAi.Metin(a, "tahminiSure")) + "     ");
            h.Append("<b>Tahmini maliyet:</b> " + Kacir(YerelAi.Metin(a, "tahminiMaliyet")) + "<br><br>");
            h.Append("<size=+1><b>Olası Nedenler</b></size><br>");
            foreach (var o in YerelAi.Liste(a, "olasiNedenler").OfType<Dictionary<string, object>>())
                h.Append("• <b>" + Kacir(YerelAi.Metin(o, "neden")) + "</b>  <color=0,150,136>%" + YerelAi.Metin(o, "olasilik") + "</color><br>   "
                         + Kacir(YerelAi.Metin(o, "aciklama")) + "<br>");
            h.Append("<br><size=+1><b>Çözüm Adımları</b></size><br>");
            int i = 1;
            foreach (var adim in YerelAi.Liste(a, "cozumAdimlari")) h.Append(i++ + ". " + Kacir(Convert.ToString(adim)) + "<br>");
            var parcalar = YerelAi.Liste(a, "gerekliParcalar").Select(p => Convert.ToString(p)).Where(p => p.Length > 0).ToList();
            if (parcalar.Count > 0) h.Append("<br><b>Gerekebilecek parçalar:</b> " + Kacir(string.Join(", ", parcalar)) + "<br>");
            string uyari = YerelAi.Metin(a, "guvenlikUyarisi");
            if (uyari.Length > 0) h.Append("<br><color=215,80,70><b>Güvenlik uyarısı:</b> " + Kacir(uyari) + "</color><br>");
            h.Append("<br><b>Müşteriye bilgilendirme mesajı:</b><br><i>" + Kacir(YerelAi.Metin(a, "musteriyeMesaj")) + "</i><br>");
            h.Append("<br><color=110,120,128><size=-1>Bu öneriler projenin kendi makine öğrenmesi modeli (Naive Bayes + TF-IDF) tarafından üretilmiştir; son karar teknisyene aittir.</size></color>");
            return h.ToString();
        }

        // ------------------------------------------------------------------ genel analiz
        private void BtnGenel_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                List<KeyValuePair<string, int>> kritik;
                using (var db = new DbTeknikServisEntities())
                    kritik = db.TBLURUN.Where(u => u.STOK <= FrmUrunler.KritikStok).OrderBy(u => u.STOK)
                               .Select(u => new { u.AD, u.STOK }).ToList()
                               .Select(u => new KeyValuePair<string, int>(u.AD, u.STOK ?? 0)).ToList();
                var a = ModelOlustur().GenelAnaliz(kritik);
                var h = new StringBuilder("<size=+2><b>Servis Kayıtları Analizi</b></size><br>" + Kacir(YerelAi.Metin(a, "ozet")) + "<br>");
                Bolum(h, "Önemli Bulgular", YerelAi.Liste(a, "onemliBulgular"));
                Bolum(h, "Tekrarlayan Arızalar (model sınıflandırması)", YerelAi.Liste(a, "tekrarlayanArizalar"));
                Bolum(h, "Yedek Parça / Stok Önerileri", YerelAi.Liste(a, "stokOnerileri"));
                Bolum(h, "İyileştirme Önerileri", YerelAi.Liste(a, "iyilestirmeOnerileri"));
                lblSonuc.Text = h.ToString();
                sonAnaliz = null;
                btnCozumEkle.Enabled = false;
                gridBenzer.DataSource = null;
                Kaydet(null, "Genel servis kayıtları analizi", a);
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
            finally { Cursor = Cursors.Default; }
        }

        private void ModelBilgisi()
        {
            var m = ModelOlustur();
            lblSonuc.Text = "<size=+2><b>Model Nasıl Çalışır?</b></size><br><br>"
                + "<b>1) Metin işleme:</b> Şikâyet küçük harfe çevrilir, kelimelere ayrılır, gereksiz kelimeler atılır ve her kelimenin ilk 4 harfi kök olarak alınır (ısınıyor / ısınma → ısın).<br><br>"
                + "<b>2) Naive Bayes sınıflandırma:</b> Her arıza nedeni için hangi kelime köklerinin ne sıklıkla geçtiği öğrenilir. Yeni şikâyette "
                + "P(neden | kelimeler) ∝ P(neden) × Π P(kelime | neden) hesaplanır; Laplace (+1) düzeltmesi ve logaritma kullanılır, sonuç yüzdeye çevrilir.<br><br>"
                + "<b>3) TF-IDF + kosinüs benzerliği:</b> Şikâyet ve geçmiş kayıtlar kelime vektörlerine çevrilir; nadir kelimeler daha önemli sayılır. "
                + "Vektörler arasındaki açıya göre en benzer geçmiş arızalar bulunur.<br><br>"
                + "<b>4) Bilgi bankası:</b> Tahmin edilen nedenin çözüm adımları, parçaları, süre/maliyet aralığı ve güvenlik uyarıları eklenir; "
                + "geçmiş kayıtların gerçek ortalama süre ve ücreti de gösterilir.<br><br>"
                + "<b>Şu anki eğitim verisi:</b> " + m.BilgiBankasiOrnek + " bilgi bankası örneği + " + m.KayitOrnek + " çözülmüş servis kaydı, "
                + m.SinifSayisi + " arıza sınıfı, " + m.SozlukBuyuklugu + " kelime kökü.<br>"
                + "<color=110,120,128>Teknisyenler arıza tespiti girdikçe model yeni örneklerle kendiliğinden gelişir.</color>";
        }

        private static void Bolum(StringBuilder h, string baslik, IEnumerable<object> maddeler)
        {
            h.Append("<br><size=+1><b>" + baslik + "</b></size><br>");
            foreach (var m in maddeler) h.Append("• " + Kacir(Convert.ToString(m)) + "<br>");
        }

        // ------------------------------------------------------------------ ortak
        private static void Kaydet(int? islemId, string girdi, Dictionary<string, object> sonuc)
        {
            string cevap = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(sonuc);
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLAIANALIZ.Add(new TBLAIANALIZ
                    {
                        ISLEMID = islemId,
                        GIRDI = girdi.Length > 1000 ? girdi.Substring(0, 1000) : girdi,
                        CEVAP = cevap,
                        MODEL = "Yerel NB+TF-IDF v1",
                        TARIH = DateTime.Now
                    });
                    db.SaveChanges();
                }
            }
            catch { /* analiz geçmişi kaydedilemese de sonuç gösterilir */ }
        }

        private void BtnCozumEkle_Click(object sender, EventArgs e)
        {
            if (sonAnaliz == null || lkpServis.EditValue == null) return;
            var ilk = YerelAi.Liste(sonAnaliz, "olasiNedenler").OfType<Dictionary<string, object>>().FirstOrDefault();
            string adimlar = string.Join(" ", YerelAi.Liste(sonAnaliz, "cozumAdimlari").Select((x, i) => (i + 1) + ") " + x));
            try
            {
                using (var db = new DbTeknikServisEntities())
                {
                    db.TBLARIZADETAY.Add(new TBLARIZADETAY
                    {
                        ISLEMID = Convert.ToInt32(lkpServis.EditValue),
                        SORUN = Kisalt("[AI] " + YerelAi.Metin(ilk, "neden"), 250),
                        ACIKLAMA = Kisalt("Tahmini maliyet: " + YerelAi.Metin(sonAnaliz, "tahminiMaliyet") + ", süre: " + YerelAi.Metin(sonAnaliz, "tahminiSure"), 250),
                        ISLEMLER = Kisalt("Önerilen: " + adimlar, 500),
                        TARIH = DateTime.Now
                    });
                    db.SaveChanges();
                }
                Gorunum.Bilgi("AI önerisi servis kaydının arıza detaylarına eklendi.");
                btnCozumEkle.Enabled = false;
            }
            catch (Exception ex) { Gorunum.Hata(ex); }
        }

        private static string Kisalt(string s, int n) => s.Length > n ? s.Substring(0, n) : s;

        // Modelden gelen metindeki < > işaretleri HTML biçimlendirmeyi bozmasın
        private static string Kacir(string s) => (s ?? "").Replace("<", "‹").Replace(">", "›").Replace("\n", "<br>");
    }
}
