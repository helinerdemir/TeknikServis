using System;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using TeknikServis.Formlar;
using TeknikServis.Yardimcilar;

namespace TeknikServis
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın giriş noktası: tema ayarlanır, önce giriş ekranı açılır,
        /// giriş başarılıysa Ribbon menülü ana form çalıştırılır.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Tarih, para ve sayı biçimleri Türkçe olsun
            var tr = new CultureInfo("tr-TR");
            Thread.CurrentThread.CurrentCulture = tr;
            Thread.CurrentThread.CurrentUICulture = tr;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // DevExpress görünümü: modern WXI teması ve Segoe UI yazı tipi
            DevExpress.UserSkins.BonusSkins.Register();
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75F);
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
            TurkceYerellestirme.Uygula();

            using (var giris = new FrmGiris())
            {
                if (giris.ShowDialog() != DialogResult.OK)
                    return;
            }

            Application.Run(new FrmAnaForm());
        }
    }
}
