using System.Security.Cryptography;
using System.Text;

namespace TeknikServis.Yardimcilar
{
    /// <summary>
    /// Şifreler veritabanında düz metin olarak değil, SHA-256 özeti olarak tutulur.
    /// Girişte yazılan şifrenin özeti alınır ve kayıtlı özetle karşılaştırılır.
    /// </summary>
    public static class Guvenlik
    {
        public static string Sha256(string metin)
        {
            using (var sha = SHA256.Create())
            {
                byte[] ozet = sha.ComputeHash(Encoding.UTF8.GetBytes(metin ?? string.Empty));
                var sb = new StringBuilder(64);
                foreach (byte b in ozet)
                    sb.Append(b.ToString("X2"));   // büyük harfli onaltılık (SQL CONVERT(...,2) ile aynı)
                return sb.ToString();
            }
        }
    }
}
