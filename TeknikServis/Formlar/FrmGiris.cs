using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>Kullanıcı giriş ekranı (Entity Framework + LINQ ile doğrulama).</summary>
    public partial class FrmGiris : XtraForm
    {
        private int hataliDeneme;

        public FrmGiris()
        {
            InitializeComponent();
            // Sol panel: mor-lacivert renk geçişi
            pnlSol.Paint += (s, e) =>
            {
                using (var b = new LinearGradientBrush(pnlSol.ClientRectangle, Renk.Mor, Renk.Lacivert, 65f))
                    e.Graphics.FillRectangle(b, pnlSol.ClientRectangle);
            };
            lblBaslik.Appearance.ForeColor = Color.White;
            lblAltBaslik.Appearance.ForeColor = Color.FromArgb(225, 220, 255);
            pnlSerit.BackColor = Color.White;
            btnGiris.Appearance.BackColor = Renk.Mor;
            btnGiris.Appearance.ForeColor = Color.White;
            btnGiris.Appearance.Options.UseBackColor = true;
            btnGiris.Appearance.Options.UseForeColor = true;
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            string kullanici = txtKullanici.Text.Trim();
            string sifre = txtSifre.Text;

            if (kullanici.Length == 0 || sifre.Length == 0)
            {
                lblHata.Text = "Kullanıcı adı ve şifre boş bırakılamaz.";
                return;
            }

            try
            {
                string ozet = Guvenlik.Sha256(sifre);
                using (var db = new DbTeknikServisEntities())
                {
                    // LINQ: kullanıcı adı ve şifre özeti eşleşen yönetici var mı?
                    bool gecerli = db.TBLADMIN.Any(a => a.KULLANICIAD == kullanici && a.SIFRE == ozet);
                    if (!gecerli)
                    {
                        hataliDeneme++;
                        lblHata.Text = "Kullanıcı adı veya şifre hatalı. (" + hataliDeneme + "/3)";
                        txtSifre.Text = string.Empty;
                        txtSifre.Focus();
                        if (hataliDeneme >= 3)
                        {
                            XtraMessageBox.Show("3 kez hatalı giriş yapıldı. Uygulama kapatılıyor.", "Güvenlik",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            DialogResult = DialogResult.Cancel;
                        }
                        return;
                    }
                }

                Oturum.KullaniciAdi = kullanici;
                Oturum.GirisZamani = DateTime.Now;
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Veritabanına bağlanılamadı.\n\n" + ex.GetBaseException().Message,
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCikis_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
