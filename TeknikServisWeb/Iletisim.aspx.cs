using System;
using System.Data;
using System.Data.SqlClient;

namespace TeknikServisWeb
{
    /// <summary>İletişim formu: mesaj TBLMESAJ tablosuna yazılır, masaüstü uygulamasında "Bildirimler > Gelen Mesajlar"da görünür.</summary>
    public partial class Iletisim : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnGonder_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;
            try
            {
                Veri.Calistir("INSERT INTO TBLMESAJ (ADSOYAD, MAIL, KONU, MESAJ, TARIH, OKUNDU) VALUES (@AD, @MAIL, @KONU, @MESAJ, GETDATE(), 0)",
                    new SqlParameter("@AD", SqlDbType.NVarChar, 60) { Value = Kes(txtAd.Text, 60) },
                    new SqlParameter("@MAIL", SqlDbType.NVarChar, 60) { Value = Kes(txtMail.Text, 60) },
                    new SqlParameter("@KONU", SqlDbType.NVarChar, 100) { Value = Kes(txtKonu.Text, 100) },
                    new SqlParameter("@MESAJ", SqlDbType.NVarChar, 1000) { Value = Kes(txtMesaj.Text, 1000) });
                pnlForm.Visible = false;
                litSonuc.Text = "<div class='mesaj basari'>Teşekkürler " + Server.HtmlEncode(txtAd.Text.Trim()) + ", mesajınız alındı. En kısa sürede e-posta ile dönüş yapacağız.</div>";
            }
            catch (Exception)
            {
                litSonuc.Text = "<div class='mesaj uyari'>Mesaj şu anda gönderilemedi. Lütfen daha sonra tekrar deneyin.</div>";
            }
        }

        private static string Kes(string s, int n)
        {
            s = (s ?? "").Trim();
            return s.Length > n ? s.Substring(0, n) : s;
        }
    }
}
