using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace TeknikServis.Yardimcilar
{
    /// <summary>
    /// API anahtarı, mail şifresi gibi gizli ayarları kaynak kodda DEĞİL, kullanıcının bilgisayarında
    /// Windows DPAPI ile şifreli olarak saklar (%AppData%\TeknikServis\ayarlar.dat).
    /// Dosya yalnızca aynı Windows kullanıcısı tarafından çözülebilir.
    /// </summary>
    public static class Ayarlar
    {
        public const string GeminiAnahtar = "GeminiApiKey";
        public const string GeminiModel = "GeminiModel";
        public const string VarsayilanModel = "gemini-3.5-flash-lite";

        private static readonly string Klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TeknikServis");
        private static readonly string Dosya = Path.Combine(Klasor, "ayarlar.dat");
        private static readonly byte[] Entropi = Encoding.UTF8.GetBytes("TeknikServis.Ayarlar");

        private static Dictionary<string, string> Oku()
        {
            var sonuc = new Dictionary<string, string>();
            if (!File.Exists(Dosya)) return sonuc;
            byte[] acik = ProtectedData.Unprotect(File.ReadAllBytes(Dosya), Entropi, DataProtectionScope.CurrentUser);
            foreach (string satir in Encoding.UTF8.GetString(acik).Split('\n'))
            {
                int i = satir.IndexOf('=');
                if (i > 0) sonuc[satir.Substring(0, i)] = Encoding.UTF8.GetString(Convert.FromBase64String(satir.Substring(i + 1)));
            }
            return sonuc;
        }

        public static string Getir(string anahtar, string varsayilan = null)
        {
            try
            {
                string deger;
                return Oku().TryGetValue(anahtar, out deger) && deger.Length > 0 ? deger : varsayilan;
            }
            catch { return varsayilan; }
        }

        public static void Kaydet(string anahtar, string deger)
        {
            var hepsi = Oku();
            hepsi[anahtar] = deger ?? string.Empty;
            var sb = new StringBuilder();
            foreach (var kv in hepsi)
                sb.Append(kv.Key).Append('=').Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(kv.Value))).Append('\n');
            Directory.CreateDirectory(Klasor);
            File.WriteAllBytes(Dosya, ProtectedData.Protect(Encoding.UTF8.GetBytes(sb.ToString()), Entropi, DataProtectionScope.CurrentUser));
        }
    }
}
