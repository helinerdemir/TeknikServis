using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Mail ve SMS ekranlarının ortak tasarımı: müşteri/servis kaydı seçimi, hazır şablonlar, mesaj ve gönderim geçmişi.
    /// FrmMail ve FrmSms bu sınıftan türetilir (kalıtım).
    /// </summary>
    public class MesajFormu : XtraForm
    {
        protected readonly bool Sms;
        private LookUpEdit lkpCari, lkpServis;
        private TextEdit txtAlici, txtKonu, txtGonderen, txtSifre;
        private ComboBoxEdit cmbSablon;
        private MemoEdit memoMesaj;
        private LabelControl lblSayac, lblDurum;
        private SimpleButton btnGonder;
        private GridControl grid;
        private GridView view;
        private bool yukleniyor;

        public MesajFormu() : this(false) { }

        protected MesajFormu(bool sms)
        {
            Sms = sms;
            if (!DesignMode) ArayuzOlustur();
            Load += (s, e) => { if (!DesignMode) { Doldur(); GecmisiListele(); } };
        }

        private void ArayuzOlustur()
        {
            BackColor = Renk.Zemin;
            var sol = new GroupControl { Text = Sms ? "Yeni SMS" : "Yeni E-Posta", Dock = DockStyle.Left, Width = 430 };
            var alan = new XtraScrollableControl { Dock = DockStyle.Fill };
            sol.Controls.Add(alan);
            int y = 10;
            lkpCari = Lookup(alan, "Müşteri", ref y);
            lkpServis = Lookup(alan, "Servis kaydı (şablonlar için)", ref y);
            txtAlici = Metin(alan, Sms ? "Cep telefonu" : "Alıcı e-posta adresi", ref y);
            Etiket(alan, "Hazır şablon", ref y);
            cmbSablon = new ComboBoxEdit { Location = new Point(12, y), Size = new Size(380, 28) };
            cmbSablon.Properties.Items.AddRange(Bildirim.Sablonlar);
            cmbSablon.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmbSablon.SelectedIndex = 0;
            alan.Controls.Add(cmbSablon); y += 38;
            if (!Sms) txtKonu = Metin(alan, "Konu", ref y);
            Etiket(alan, "Mesaj", ref y);
            memoMesaj = new MemoEdit { Location = new Point(12, y), Size = new Size(380, Sms ? 110 : 170) };
            alan.Controls.Add(memoMesaj); y += memoMesaj.Height + 4;
            lblSayac = new LabelControl { Location = new Point(12, y), Text = "" };
            lblSayac.Appearance.ForeColor = Renk.SoluYazi;
            alan.Controls.Add(lblSayac); y += 24;
            btnGonder = new SimpleButton { Text = Sms ? "SMS Gönder" : "E-Posta Gönder", Location = new Point(12, y), Size = new Size(380, 38) };
            btnGonder.Appearance.BackColor = Renk.Mor; btnGonder.Appearance.ForeColor = Color.White;
            btnGonder.Appearance.Options.UseBackColor = btnGonder.Appearance.Options.UseForeColor = true;
            btnGonder.Click += BtnGonder_Click;
            alan.Controls.Add(btnGonder); y += 46;
            lblDurum = new LabelControl { Location = new Point(12, y), AutoSizeMode = LabelAutoSizeMode.Vertical, Width = 380 };
            lblDurum.Appearance.ForeColor = Renk.SoluYazi;
            lblDurum.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            alan.Controls.Add(lblDurum); y += 50;

            if (Sms)
            {
                lblDurum.Text = "Simülasyon modu: Gerçek SMS göndermek ücretli bir operatör hesabı (Netgsm, İleti Merkezi vb.) gerektirir. "
                              + "Bu modda numara ve mesaj doğrulanır, SMS adedi hesaplanır ve gönderim kayda alınır. "
                              + "Gerçek operatöre geçmek için yalnızca Bildirim.SmsGonder metodu değişir.";
            }
            else
            {
                var ayar = new GroupControl { Text = "Gönderen Hesap (Gmail)", Location = new Point(8, y), Size = new Size(390, 210) };
                int ay = 30;
                txtGonderen = Metin(ayar, "Gmail adresi", ref ay);
                txtSifre = Metin(ayar, "Uygulama şifresi (16 hane)", ref ay);
                txtSifre.Properties.UseSystemPasswordChar = true;
                txtGonderen.Width = txtSifre.Width = 360;
                var btnAyar = new SimpleButton { Text = "Ayarları Kaydet (şifreli)", Location = new Point(12, ay), Size = new Size(180, 32) };
                btnAyar.Click += (s, e) =>
                {
                    if (!Bildirim.MailGecerli(txtGonderen.Text)) { Gorunum.Uyari("Geçerli bir Gmail adresi girin."); return; }
                    Ayarlar.Kaydet(Bildirim.MailAdresi, txtGonderen.Text.Trim());
                    if (txtSifre.Text.Length > 0) Ayarlar.Kaydet(Bildirim.MailSifre, txtSifre.Text.Trim());
                    txtSifre.Text = string.Empty;
                    AyarDurumu();
                    Gorunum.Bilgi("Mail ayarları bilgisayarınızda şifreli olarak saklandı (kaynak kodda veya veritabanında değil).");
                };
                var bilgi = new LabelControl { Location = new Point(200, ay + 2), Text = "Google Hesabı > Güvenlik >\n2 Adımlı Doğrulama > Uygulama şifreleri" };
                bilgi.Appearance.ForeColor = Renk.SoluYazi;
                ayar.Controls.Add(btnAyar); ayar.Controls.Add(bilgi);
                alan.Controls.Add(ayar);
            }

            var sag = new GroupControl { Text = "Gönderim Geçmişi", Dock = DockStyle.Fill };
            grid = new GridControl { Dock = DockStyle.Fill };
            view = new GridView(grid);
            grid.MainView = view;
            Gorunum.GridAyarla(view);
            view.RowCellStyle += (s, e) =>
            {
                if (e.Column.FieldName == "DURUM")
                    e.Appearance.ForeColor = Convert.ToString(e.CellValue) == "Gönderildi" ? Renk.Yesil : Renk.Kirmizi;
            };
            sag.Controls.Add(grid);
            Controls.Add(sag);
            Controls.Add(sol);

            lkpCari.EditValueChanged += (s, e) => { if (!yukleniyor) CariSecildi(); };
            lkpServis.EditValueChanged += (s, e) => { if (!yukleniyor) ServisSecildi(); };
            cmbSablon.SelectedIndexChanged += (s, e) => SablonUygula();
            memoMesaj.EditValueChanged += (s, e) => SayacGuncelle();
        }

        private static void Etiket(Control ana, string metin, ref int y)
        {
            var l = new LabelControl { Text = metin, Location = new Point(12, y) };
            l.Appearance.ForeColor = Renk.Yazi;
            ana.Controls.Add(l);
            y += 20;
        }

        private static TextEdit Metin(Control ana, string baslik, ref int y)
        {
            Etiket(ana, baslik, ref y);
            var t = new TextEdit { Location = new Point(12, y), Size = new Size(380, 28) };
            ana.Controls.Add(t);
            y += 38;
            return t;
        }

        private static LookUpEdit Lookup(Control ana, string baslik, ref int y)
        {
            Etiket(ana, baslik, ref y);
            var l = new LookUpEdit { Location = new Point(12, y), Size = new Size(380, 28) };
            l.Properties.NullText = "Seçiniz";
            l.Properties.DisplayMember = "AD";
            l.Properties.ValueMember = "ID";
            l.Properties.Columns.Add(new LookUpColumnInfo("AD", baslik));
            l.Properties.SearchMode = SearchMode.AutoFilter;
            ana.Controls.Add(l);
            y += 38;
            return l;
        }

        private void Doldur()
        {
            yukleniyor = true;
            using (var db = new DbTeknikServisEntities())
            {
                lkpCari.Properties.DataSource = db.TBLCARI.OrderBy(c => c.AD)
                    .Select(c => new { c.ID, AD = c.AD + " " + c.SOYAD + (Sms ? " - " + c.TELEFON : " - " + c.MAIL) }).ToList();
                lkpServis.Properties.DataSource = db.TBLURUNKABUL.OrderByDescending(k => k.ISLEMID)
                    .Select(k => new { ID = k.ISLEMID, AD = "TS-" + k.ISLEMID + "  " + k.TBLCARI.AD + " " + k.TBLCARI.SOYAD + " - " + k.TBLURUN.AD + " (" + k.DURUM + ")" }).ToList();
            }
            yukleniyor = false;
            if (!Sms) AyarDurumu();
            SayacGuncelle();
        }

        private void AyarDurumu()
        {
            string adres = Ayarlar.Getir(Bildirim.MailAdresi);
            txtGonderen.Text = adres;
            txtSifre.Properties.NullValuePrompt = string.IsNullOrEmpty(Ayarlar.Getir(Bildirim.MailSifre)) ? "Henüz girilmedi" : "Kayıtlı (değiştirmek için yazın)";
            lblDurum.Text = Bildirim.MailAyarliMi ? "Gönderen: " + adres + "  •  Gmail SMTP (smtp.gmail.com:587, SSL)"
                                                  : "Mail göndermek için aşağıdan Gmail adresinizi ve uygulama şifrenizi kaydedin.";
        }

        private void CariSecildi()
        {
            if (lkpCari.EditValue == null) return;
            using (var db = new DbTeknikServisEntities())
            {
                var c = db.TBLCARI.Find(Convert.ToInt32(lkpCari.EditValue));
                if (c != null) txtAlici.Text = Sms ? c.TELEFON : c.MAIL;
            }
        }

        private void ServisSecildi()
        {
            if (lkpServis.EditValue == null) return;
            using (var db = new DbTeknikServisEntities())
            {
                var k = db.TBLURUNKABUL.Find(Convert.ToInt32(lkpServis.EditValue));
                if (k?.CARI != null) { lkpCari.EditValue = k.CARI; CariSecildi(); }
            }
            if (cmbSablon.SelectedIndex <= 0) cmbSablon.SelectedIndex = 1; else SablonUygula();
        }

        private void SablonUygula()
        {
            int? islem = lkpServis.EditValue == null ? (int?)null : Convert.ToInt32(lkpServis.EditValue);
            if (cmbSablon.SelectedIndex > 0 && islem == null) { lblSayac.Text = "Şablon için önce bir servis kaydı seçin."; return; }
            string konu, metin;
            Bildirim.SablonUret(cmbSablon.Text, islem, Sms, out konu, out metin);
            if (cmbSablon.SelectedIndex == 0) return;
            if (txtKonu != null) txtKonu.Text = konu;
            memoMesaj.Text = metin;
        }

        private void SayacGuncelle()
        {
            string m = memoMesaj.Text ?? "";
            lblSayac.Text = Sms ? m.Length + " karakter  •  " + Bildirim.SmsAdedi(m) + " SMS" : m.Length + " karakter";
        }

        /// <summary>Başka ekrandan (örn. servis kayıtları) bir servis kaydı için mesaj hazırlamak.</summary>
        public void ServisSec(int islemId)
        {
            lkpServis.EditValue = islemId;
        }

        /// <summary>Alıcı ve konuyu doldurur (örn. web'den gelen mesajı yanıtlarken).</summary>
        public void Hazirla(string alici, string konu)
        {
            txtAlici.Text = alici;
            if (txtKonu != null) txtKonu.Text = konu;
            memoMesaj.Focus();
        }

        private async void BtnGonder_Click(object sender, EventArgs e)
        {
            string alici = txtAlici.Text.Trim(), mesaj = memoMesaj.Text.Trim(), konu = txtKonu?.Text.Trim() ?? "";
            if (Sms && Bildirim.TelefonDuzelt(alici) == null) { Gorunum.Uyari("Geçerli bir cep telefonu girin (05xx xxx xx xx)."); return; }
            if (!Sms && !Bildirim.MailGecerli(alici)) { Gorunum.Uyari("Geçerli bir e-posta adresi girin."); return; }
            if (!Sms && konu.Length == 0) { Gorunum.Uyari("Konu boş olamaz."); return; }
            if (mesaj.Length == 0) { Gorunum.Uyari("Mesaj boş olamaz."); return; }
            btnGonder.Enabled = false;
            btnGonder.Text = "Gönderiliyor...";
            try
            {
                if (Sms) await Task.Run(() => Bildirim.SmsGonder(alici, mesaj));
                else await Task.Run(() => Bildirim.MailGonder(alici, konu, mesaj));
                Gorunum.Bilgi(Sms ? "SMS gönderildi (simülasyon) ve kayda alındı." : "E-posta gönderildi.");
                memoMesaj.Text = string.Empty;
                cmbSablon.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                string m = ex.Message;
                if (m.Contains("5.7.0") || m.Contains("Authentication") || m.Contains("5.7.8"))
                    m = "Gmail girişi reddedildi. Normal şifre değil, 16 haneli 'uygulama şifresi' kullanılmalı.\n\nAyrıntı: " + ex.Message;
                Gorunum.Uyari(m);
            }
            finally
            {
                btnGonder.Enabled = true;
                btnGonder.Text = Sms ? "SMS Gönder" : "E-Posta Gönder";
                GecmisiListele();
            }
        }

        private void GecmisiListele()
        {
            string tur = Sms ? "SMS" : "Mail";
            using (var db = new DbTeknikServisEntities())
            {
                grid.DataSource = db.TBLBILDIRIM.Where(b => b.TUR == tur).OrderByDescending(b => b.ID).ToList()
                    .Select(b => new { b.TARIH, b.ALICI, b.KONU, b.ICERIK, DURUM = b.BASARILI == true ? "Gönderildi" : "Hata", b.HATA }).ToList();
            }
            Gorunum.Basliklar(view, "TARIH", "Tarih", "ALICI", "Alıcı", "KONU", "Konu", "ICERIK", "Mesaj", "DURUM", "Durum", "HATA", "Hata");
            if (view.Columns["TARIH"] != null) view.Columns["TARIH"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            if (view.Columns["TARIH"] != null) view.Columns["TARIH"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        }
    }
}
