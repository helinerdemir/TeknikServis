using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting.BarCode;
using TeknikServis.Yardimcilar;

namespace TeknikServis.Formlar
{
    /// <summary>Ürün seri numarası için QR kod üretir ve PNG olarak kaydeder (DevExpress BarCodeControl).</summary>
    public partial class FrmQrKod : XtraForm
    {
        public FrmQrKod() : this(string.Empty) { }

        public FrmQrKod(string seriNo)
        {
            InitializeComponent();
            // QR kod üretici. Byte modu: web adresindeki küçük harf ve ":/?=" işaretlerini destekler
            barCode.Symbology = new QRCodeGenerator { CompactionMode = QRCodeCompactionMode.Byte };
            barCode.ShowText = false;
            barCode.AutoModule = true;
            txtSeriNo.Text = seriNo;
            if (seriNo.Length > 0) Olustur();
        }

        private void Olustur()
        {
            string seri = txtSeriNo.Text.Trim().ToUpper();
            if (seri.Length == 0) { Gorunum.Uyari("Seri numarası yazın."); return; }
            barCode.Text = Bildirim.WebAdresi + "?seri=" + Uri.EscapeDataString(seri);   // telefonla okutunca web sorgu sayfası açılır
            lblAlt.Text = "Seri No: " + seri;
        }

        private void BtnOlustur_Click(object sender, EventArgs e)
        {
            Olustur();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(barCode.Text)) { Gorunum.Uyari("Önce QR kodu oluşturun."); return; }
            using (var dlg = new SaveFileDialog { Filter = "PNG Resmi|*.png", FileName = "QR_" + barCode.Text + ".png" })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                using (var bmp = new Bitmap(barCode.Width, barCode.Height))
                {
                    barCode.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                    bmp.Save(dlg.FileName, ImageFormat.Png);
                }
                Gorunum.Bilgi("QR kod kaydedildi:\n" + dlg.FileName);
            }
        }
    }
}
