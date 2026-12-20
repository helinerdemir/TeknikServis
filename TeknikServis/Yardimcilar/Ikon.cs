using DevExpress.Utils.Svg;

namespace TeknikServis.Yardimcilar
{
    /// <summary>
    /// DevExpress'in hazır SVG ikon kütüphanesinden ikon getirir (kaynak adlarında boşluk %20 olarak yazılır).
    /// İkon bulunamazsa uygulama hata vermez, buton ikonsuz görünür.
    /// </summary>
    public static class Ikon
    {
        public static SvgImage Getir(string yol)
        {
            try
            {
                return DevExpress.Images.ImageResourceCache.Default.GetSvgImage("svgimages/" + yol.Replace(" ", "%20") + ".svg");
            }
            catch
            {
                return null;
            }
        }
    }
}
