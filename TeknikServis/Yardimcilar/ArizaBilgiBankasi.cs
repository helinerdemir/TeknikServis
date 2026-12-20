namespace TeknikServis.Yardimcilar
{
    /// <summary>Bilgi bankasındaki tek bir arıza tanımı (yapay zekâ modelinin başlangıç eğitim verisi).</summary>
    public class ArizaTanimi
    {
        public string Kategori, Neden, AnahtarKelimeler, Aciklama, Sure, Maliyet, Aciliyet, Guvenlik;
        public string[] Adimlar, Parcalar;
        public decimal MinFiyat, MaxFiyat;

        public ArizaTanimi(string kategori, string neden, string kelimeler, string aciklama, string[] adimlar, string[] parcalar,
                           string sure, decimal min, decimal max, string aciliyet = "Orta", string guvenlik = "")
        {
            Kategori = kategori; Neden = neden; AnahtarKelimeler = kelimeler; Aciklama = aciklama; Adimlar = adimlar;
            Parcalar = parcalar; Sure = sure; MinFiyat = min; MaxFiyat = max; Aciliyet = aciliyet; Guvenlik = guvenlik;
            Maliyet = min.ToString("N0") + " - " + max.ToString("N0") + " TL";
        }
    }

    /// <summary>Teknik servislerde sık görülen arızalar (kategori, belirtiler, çözüm, parça, süre, maliyet).</summary>
    public static class ArizaBilgiBankasi
    {
        private static readonly string[] Yok = new string[0];

        public static readonly ArizaTanimi[] Tanimlar =
        {
            // ---------------- Bilgisayar
            new ArizaTanimi("Bilgisayar", "RAM / bellek temas sorunu", "açılmıyor ekran gelmiyor görüntü yok bip sesi şarj ışığı yanıyor fan dönüyor siyah ekran",
                "Cihaz enerji alıyor ama görüntü yoksa en sık sebep RAM modülünün temassızlığıdır.",
                new[] { "RAM modüllerini çıkarıp pinleri silgi/izopropil alkolle temizleyin", "Tek RAM ile ve farklı yuvada deneyin", "MemTest ile bellek testi yapın", "Sorun sürerse anakart görüntü devresini kontrol edin" },
                new[] { "RAM modülü (gerekirse)" }, "Aynı gün - 1 gün", 500, 1500),
            new ArizaTanimi("Bilgisayar", "Aşırı ısınma (fan / termal macun)", "fan ses gürültü ısınıyor kendini kapatıyor oyun kapanıyor yavaşlıyor sıcak",
                "Fan ve soğutucu tozla dolduğunda ya da termal macun kuruduğunda işlemci aşırı ısınır, cihaz kendini korumak için kapanır.",
                new[] { "Fan ve soğutucu kanallarını temizleyin", "İşlemci/ekran kartı termal macununu yenileyin", "Fan rulmanı sesliyse fanı değiştirin", "Stres testiyle sıcaklıkları doğrulayın" },
                new[] { "Termal macun", "Fan (gerekirse)" }, "1 gün", 600, 1500),
            new ArizaTanimi("Bilgisayar", "Sıvı teması / klavye arızası", "klavye tuş çalışmıyor sıvı döküldü su çay kahve basmıyor",
                "Sıvı teması klavye devresinde kısa devre ve oksitlenmeye yol açar.",
                new[] { "Cihazın enerjisini hemen kesin, bataryayı ayırın", "Anakartı sıvı temasına karşı inceleyin, alkolle temizleyin", "Klavyeyi değiştirin", "Anakartta korozyon varsa ultrasonik temizlik yapın" },
                new[] { "Klavye", "Gerekirse anakart onarımı" }, "2 - 5 gün (parça)", 1500, 4000, "Yüksek", "Sıvı temasında cihazı şarja takmayın ve çalıştırmayın."),
            new ArizaTanimi("Bilgisayar", "Disk arızası / yazılım sorunu", "yavaş donuyor mavi ekran açılış uzun windows açılmıyor disk hata",
                "Yavaşlık ve donmalar çoğunlukla diskin bozulmasından veya işletim sistemi sorunlarından kaynaklanır.",
                new[] { "Disk sağlığını (SMART) kontrol edin", "Gerekirse SSD'ye geçin ve verileri taşıyın", "İşletim sistemini onarın/yeniden kurun" },
                new[] { "SSD (gerekirse)" }, "1 - 2 gün", 800, 3000),
            new ArizaTanimi("Bilgisayar", "Şarj devresi / adaptör arızası", "şarj olmuyor şarj almıyor adaptör ışık yanmıyor pil",
                "Adaptör, şarj soketi ya da anakarttaki şarj entegresi arızalı olabilir.",
                new[] { "Adaptörü ölçü aletiyle test edin", "Şarj soketini kontrol edin", "Şarj entegresini ve sigortayı kontrol edin" },
                new[] { "Adaptör", "Şarj soketi" }, "1 - 3 gün", 400, 2500),
            // ---------------- Telefon / Tablet
            new ArizaTanimi("Telefon", "Batarya şişmesi / ömrü bitmiş", "ısınıyor şarj çabuk bitiyor şişmiş kabarık arka kapak kapanıyor batarya pil",
                "Batarya ömrünü tamamladığında kapasite düşer, şişme durumunda yangın riski oluşur.",
                new[] { "Batarya sağlığını kontrol edin", "Şişme varsa cihazı şarja takmadan bataryayı değiştirin", "Değişim sonrası şarj testi yapın" },
                new[] { "Orijinal batarya" }, "Aynı gün - 2 gün", 1000, 2500, "Yüksek", "Şişmiş batarya delinirse yanabilir; cihazı şarj etmeyin."),
            new ArizaTanimi("Telefon", "Ekran / dokunmatik kırığı", "ekran kırıldı çatladı dokunmatik çalışmıyor çizgi görüntü yok",
                "Darbe sonucu ön cam ve panel hasar görmüştür; dokunmatik katman da etkilenmiş olabilir.",
                new[] { "Hasarın yalnızca camda mı panelde mi olduğunu belirleyin", "Ekran (panel) değişimi yapın", "Dokunmatik ve görüntü testini yapın" },
                new[] { "Ekran paneli" }, "1 - 2 gün", 2500, 9000),
            new ArizaTanimi("Telefon", "Şarj soketi arızası", "şarj olmuyor kablo takılınca şarj almıyor gevşek soket",
                "Şarj soketine dolan kir veya soketin kırılması temasa engel olur.",
                new[] { "Soketi temizleyin", "Farklı kablo ve adaptörle deneyin", "Gerekirse şarj soketi/fleksini değiştirin" },
                new[] { "Şarj soketi" }, "Aynı gün", 400, 1200),
            new ArizaTanimi("Tablet", "Batarya / şarj sorunu", "şarj çabuk bitiyor şarj olmuyor kapanıyor ısınıyor",
                "Tabletlerde batarya yıpranması ve şarj soketi sorunları sık görülür.",
                new[] { "Batarya sağlığını ölçün", "Şarj soketini kontrol edin", "Gerekirse batarya değiştirin" },
                new[] { "Batarya" }, "1 - 2 gün", 900, 2500),
            new ArizaTanimi("Tablet", "Ekran / dokunmatik arızası", "ekran kırık dokunmatik basmıyor görüntü yok",
                "Dokunmatik digitizer veya LCD panel hasarlı olabilir.",
                new[] { "Digitizer ve LCD'yi ayrı ayrı test edin", "Hasarlı parçayı değiştirin" },
                new[] { "Ekran / dokunmatik panel" }, "1 - 3 gün", 1500, 6000),
            // ---------------- Televizyon
            new ArizaTanimi("Televizyon", "Panel LED aydınlatma arızası", "ses var görüntü yok ekran karanlık siyah ışık yok",
                "Ses gelip görüntünün karanlık olması, arka aydınlatma LED barlarının arızalandığını gösterir.",
                new[] { "Ekrana el feneri tutarak silik görüntü olup olmadığını kontrol edin", "LED barları test edin", "Arızalı LED bar setini değiştirin" },
                new[] { "LED bar seti" }, "2 - 7 gün (parça)", 1500, 4000),
            new ArizaTanimi("Televizyon", "Güç kartı arızası", "kapanıp açılıyor açılmıyor kendi kendine kapanıyor standby ışığı yanıp sönüyor",
                "Güç kartındaki kondansatörler zamanla şişer, cihaz kendi kendine kapanıp açılır.",
                new[] { "Güç kartı çıkış voltajlarını ölçün", "Şişmiş kondansatörleri değiştirin", "Gerekirse güç kartını komple değiştirin" },
                new[] { "Kondansatör seti", "Güç kartı" }, "1 - 3 gün", 1200, 3500, "Orta", "Güç kartında yüksek gerilim bulunur; fişi çekip kondansatörleri deşarj edin."),
            new ArizaTanimi("Televizyon", "Anakart / yazılım sorunu", "logo ekranında kalıyor kumanda çalışmıyor uygulama açılmıyor donuyor",
                "Yazılım bozulması veya anakart arızası açılışta takılmaya neden olur.",
                new[] { "Fabrika ayarlarına döndürün", "Yazılımı USB ile güncelleyin", "Sorun sürerse anakartı değiştirin" },
                new[] { "Anakart (gerekirse)" }, "1 - 5 gün", 800, 4000),
            // ---------------- Beyaz eşya
            new ArizaTanimi("Beyaz Eşya", "Su giriş valfi arızası", "su almıyor e02 hata kodu su gelmiyor çamaşır makinesi",
                "Su giriş valfi bobini arızalandığında makine su alamaz ve hata kodu verir.",
                new[] { "Musluk ve hortum filtresini kontrol edin", "Valf bobin direncini ölçün", "Arızalı su giriş valfini değiştirin" },
                new[] { "Su giriş valfi" }, "Aynı gün - 1 gün", 600, 1200),
            new ArizaTanimi("Beyaz Eşya", "Tahliye pompası / filtre tıkanıklığı", "su tahliye etmiyor su boşaltmıyor su kalıyor ıslak kirli tabaklar",
                "Pompa filtresinin tıkanması ya da tahliye pompasının arızası suyun boşalmasını engeller.",
                new[] { "Pompa filtresini temizleyin", "Tahliye hortumunu kontrol edin", "Pompa motorunu test edin, gerekirse değiştirin" },
                new[] { "Tahliye pompası (gerekirse)" }, "Aynı gün", 400, 1300),
            new ArizaTanimi("Beyaz Eşya", "Rezistans / ısıtıcı arızası", "ısıtmıyor soğuk yıkıyor kurutmuyor sıcak su yok",
                "Rezistans yandığında su ısıtılamaz, yıkama ve kurutma verimi düşer.",
                new[] { "Rezistans direncini ölçün", "Termostat/NTC sensörünü kontrol edin", "Arızalı rezistansı değiştirin" },
                new[] { "Rezistans", "NTC sensör" }, "1 gün", 700, 1600),
            new ArizaTanimi("Beyaz Eşya", "Soğutma (gaz / kompresör) sorunu", "soğutmuyor buzdolabı buzluk karlanma kompresör çalışmıyor",
                "Gaz kaçağı, kompresör veya fan arızası soğutmayı durdurur.",
                new[] { "Kompresörün çalışıp çalışmadığını kontrol edin", "No-frost fanını ve defrost sistemini kontrol edin", "Gaz kaçağı varsa tespit edip gaz dolumu yapın" },
                new[] { "Gaz dolumu", "Fan motoru (gerekirse)" }, "1 - 2 gün", 1000, 4500),
            // ---------------- Küçük ev aletleri
            new ArizaTanimi("Küçük Ev Aletleri", "Kireçlenme ve conta yıpranması", "su akıtıyor kahve az çıkıyor soğuk kahve kireç sızdırıyor",
                "Kireç birikimi su akışını azaltır, yıpranan conta sızdırmaya neden olur.",
                new[] { "Kireç sökücü programını çalıştırın", "Su haznesi ve demleme ünitesi contalarını değiştirin", "Basınç ve sıcaklık testini yapın" },
                new[] { "Conta seti", "Kireç sökücü" }, "Aynı gün - 1 gün", 400, 900),
            new ArizaTanimi("Küçük Ev Aletleri", "Sensör / navigasyon arızası", "robot süpürge şarj istasyonuna dönmüyor haritalama hata sensör",
                "Lidar/kızılötesi sensörlerin kirlenmesi veya arızası navigasyonu bozar.",
                new[] { "Sensörleri temizleyin", "Yazılımı güncelleyin", "Lidar motorunu test edin, gerekirse değiştirin" },
                new[] { "Lidar modülü (gerekirse)" }, "1 - 3 gün", 500, 2000),
            // ---------------- Yazıcı
            new ArizaTanimi("Yazıcı", "Fırın (fuser) ünitesi / kağıt alma makarası", "kağıt sıkıştırıyor çizgi baskı leke kağıt almıyor",
                "Fuser filminin yırtılması ve makaraların aşınması kağıt sıkışmasına ve baskı hatalarına yol açar.",
                new[] { "Kağıt yolunu temizleyin", "Kağıt alma makaralarını değiştirin", "Fuser ünitesini değiştirin", "Test sayfası basın" },
                new[] { "Fuser ünitesi", "Kağıt alma makarası" }, "1 gün", 900, 2000),
            new ArizaTanimi("Yazıcı", "Kartuş / mürekkep sistemi sorunu", "silik baskı renk çıkmıyor mürekkep tanklı kafa tıkalı",
                "Baskı kafasındaki mürekkep kuruması renklerin çıkmamasına neden olur.",
                new[] { "Kafa temizleme yapın", "Mürekkep hortumlarını kontrol edin", "Gerekirse baskı kafasını değiştirin" },
                new[] { "Mürekkep", "Baskı kafası (gerekirse)" }, "Aynı gün - 2 gün", 300, 1800),
        };
    }
}
