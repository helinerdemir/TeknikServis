using System;

namespace TeknikServis.Yardimcilar
{
    /// <summary>Giriş yapan kullanıcının bilgisini uygulama boyunca tutar.</summary>
    public static class Oturum
    {
        public static string KullaniciAdi { get; set; }
        public static DateTime GirisZamani { get; set; }
    }
}
