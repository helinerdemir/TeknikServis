/* =====================================================================
   02 – Örnek veri tamamlama
   Veritabanında kurstan gelen kategori/ürünler olduğu için 01 scriptindeki
   örnek ürünler ve servis kayıtları eklenmemişti. Bu script mevcut verilere
   dokunmadan örnek ürünleri mevcut kategorilere bağlar ve servis/satış
   kayıtlarını ekler. Tekrar çalıştırılabilir.
   ===================================================================== */
USE DbTeknikServis;
GO
SET NOCOUNT ON;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.TBLKATEGORI WHERE AD IN (N'TABLET', N'Tablet'))
    INSERT INTO dbo.TBLKATEGORI (AD) VALUES (N'TABLET');
IF NOT EXISTS (SELECT 1 FROM dbo.TBLKATEGORI WHERE AD IN (N'YAZICI', N'Yazıcı'))
    INSERT INTO dbo.TBLKATEGORI (AD) VALUES (N'YAZICI');
GO
IF OBJECT_ID('tempdb..#KATMAP') IS NOT NULL DROP TABLE #KATMAP;
CREATE TABLE #KATMAP (DEMO nvarchar(30), GERCEK nvarchar(30));
INSERT INTO #KATMAP VALUES
 (N'Bilgisayar', N'BILGISAYAR'), (N'Telefon', N'TELEFON'), (N'Tablet', N'TABLET'),
 (N'Televizyon', N'TV'), (N'Beyaz Eşya', N'BEYAZ ESYA'),
 (N'Küçük Ev Aletleri', N'KUCUK EV ALETI'), (N'Yazıcı', N'YAZICI');
INSERT INTO dbo.TBLURUN (AD, MARKA, ALISFIYAT, SATISFIYAT, STOK, KATEGORI, DURUM)
SELECT v.AD, v.MARKA, v.ALIS, v.SATIS, v.STOK, k.ID, 1
FROM (VALUES
 (N'Dizüstü Bilgisayar 15.6" i5', N'Lenovo',  18000, 22500, 25, N'Bilgisayar'),
 (N'Dizüstü Bilgisayar 14" Ryzen 7', N'Asus', 21000, 26500, 12, N'Bilgisayar'),
 (N'Masaüstü Bilgisayar i7',      N'Casper',  24000, 29900,  8, N'Bilgisayar'),
 (N'Akıllı Telefon Galaxy A55',   N'Samsung', 13000, 16500, 40, N'Telefon'),
 (N'Akıllı Telefon iPhone 15',    N'Apple',   42000, 51000, 10, N'Telefon'),
 (N'Akıllı Telefon Redmi Note 13',N'Xiaomi',   9000, 11500, 35, N'Telefon'),
 (N'Tablet Galaxy Tab S9 FE',     N'Samsung', 11000, 14000, 15, N'Tablet'),
 (N'Tablet iPad 10. Nesil',       N'Apple',   15000, 18500,  6, N'Tablet'),
 (N'55" 4K Smart TV',             N'LG',      20000, 25000,  9, N'Televizyon'),
 (N'50" QLED Smart TV',           N'Samsung', 19000, 23500,  4, N'Televizyon'),
 (N'Çamaşır Makinesi 9 kg',       N'Arçelik', 16000, 20000,  7, N'Beyaz Eşya'),
 (N'Bulaşık Makinesi',            N'Bosch',   17000, 21500,  3, N'Beyaz Eşya'),
 (N'No-Frost Buzdolabı',          N'Beko',    22000, 27500,  5, N'Beyaz Eşya'),
 (N'Robot Süpürge',               N'Xiaomi',   6000,  8000, 18, N'Küçük Ev Aletleri'),
 (N'Espresso Kahve Makinesi',     N'Philips',  5000,  6800,  2, N'Küçük Ev Aletleri'),
 (N'Lazer Yazıcı',                N'HP',       4500,  6000, 11, N'Yazıcı'),
 (N'Tanklı Mürekkep Yazıcı',      N'Epson',    5500,  7200,  1, N'Yazıcı')
) v(AD, MARKA, ALIS, SATIS, STOK, KAT)
JOIN #KATMAP m ON m.DEMO = v.KAT
JOIN dbo.TBLKATEGORI k ON k.AD = m.GERCEK
WHERE NOT EXISTS (SELECT 1 FROM dbo.TBLURUN x WHERE x.AD = v.AD AND x.MARKA = v.MARKA);
GO


/* ---------- Servis kayıtları (arızalı ürün kabul) --------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.TBLURUNKABUL)
BEGIN
    INSERT INTO dbo.TBLURUNKABUL (URUN, CARI, PERSONEL, GELISTARIH, CIKISTARIHI, SERINO, ARIZA, DURUM)
    SELECT u.ID, c.ID, p.ID,
           DATEADD(DAY, -v.GUN, CAST(GETDATE() AS date)),
           CASE WHEN v.CIKIS IS NULL THEN NULL ELSE DATEADD(DAY, -v.CIKIS, CAST(GETDATE() AS date)) END,
           v.SERINO, v.ARIZA, v.DURUM
    FROM (VALUES
     (N'Dizüstü Bilgisayar 15.6" i5',   N'Ali',   N'Ahmet', 28, 24,   N'LNV-2024-0001', N'Cihaz açılmıyor, şarj ışığı yanıyor ama ekran hiç gelmiyor.', N'Teslim Edildi'),
     (N'Akıllı Telefon Galaxy A55',     N'Fatma', N'Mehmet',20, NULL, N'SMS-A55-1002',  N'Telefon çok çabuk ısınıyor, şarjı yarım günde bitiyor ve arka kapak kabarık.', N'Tamirde'),
     (N'55" 4K Smart TV',               N'Hasan', N'Emre',  18, NULL, N'LG-55UQ-3003',  N'Ses geliyor ama görüntü yok, ekran tamamen karanlık.', N'Parça Bekliyor'),
     (N'Çamaşır Makinesi 9 kg',         N'Merve', N'Ahmet', 15, 10,   N'ARC-9KG-4004',  N'Makine su almıyor, ekranda E02 hata kodu çıkıyor.', N'Tamamlandı'),
     (N'Lazer Yazıcı',                  N'Burak', N'Mehmet',14, 9,    N'HP-LJ-5005',    N'Sürekli kağıt sıkıştırıyor, çıktılarda dikey siyah çizgiler var.', N'Teslim Edildi'),
     (N'Akıllı Telefon iPhone 15',      N'Selin', N'Emre',  9,  NULL, N'APL-15-6006',   N'Ekran kırıldı, dokunmatik bazı bölgelerde çalışmıyor.', N'Tamirde'),
     (N'Bulaşık Makinesi',              N'Can',   N'Ahmet', 6,  NULL, N'BSC-DW-7007',   N'Program bitiyor ama tabaklar ıslak ve kirli kalıyor, su tahliye etmiyor.', N'Kabul Edildi'),
     (N'Dizüstü Bilgisayar 14" Ryzen 7',N'Gizem', N'Mehmet',12, 8,    N'ASS-R7-8008',   N'Fan çok yüksek ses çıkarıyor, oyun açınca bilgisayar kendini kapatıyor.', N'Tamamlandı'),
     (N'Robot Süpürge',                 N'Ali',   N'Emre',  4,  NULL, N'XMI-RS-9009',   N'Şarj istasyonuna geri dönmüyor, haritalama hatası veriyor.', N'Kabul Edildi'),
     (N'Espresso Kahve Makinesi',       N'Fatma', N'Ahmet', 11, 6,    N'PHL-KM-1010',   N'Altından su akıtıyor, kahve çok az ve soğuk çıkıyor.', N'Teslim Edildi'),
     (N'Dizüstü Bilgisayar 15.6" i5',   N'Hasan', N'Mehmet',3,  NULL, N'LNV-2024-0011', N'Klavyeye çay döküldü, bazı tuşlar çalışmıyor.', N'Parça Bekliyor'),
     (N'50" QLED Smart TV',             N'Merve', N'Emre',  2,  NULL, N'SMS-QL-1212',   N'Televizyon kendi kendine kapanıp tekrar açılıyor.', N'Tamirde')
    ) v(URUNAD, CARIAD, PERSAD, GUN, CIKIS, SERINO, ARIZA, DURUM)
    JOIN dbo.TBLURUN     u ON u.AD = v.URUNAD
    JOIN dbo.TBLCARI     c ON c.AD = v.CARIAD
    JOIN dbo.TBLPERSONEL p ON p.AD = v.PERSAD;

    -- Tetikleyicinin eklediği "kabul edildi" satırlarının tarihini kabul tarihine çek
    UPDATE t SET t.TARIH = k.GELISTARIH
    FROM dbo.TBLURUNTAKIP t JOIN dbo.TBLURUNKABUL k ON k.ISLEMID = t.ISLEMID;

    -- Teknisyen arıza tespitleri
    INSERT INTO dbo.TBLARIZADETAY (ISLEMID, SORUN, ACIKLAMA, ONFIYAT, NETFIYAT, ISLEMLER, TARIH)
    SELECT k.ISLEMID, v.SORUN, v.ACIKLAMA, v.ONF, v.NETF, v.ISLEM, DATEADD(DAY, 1, k.GELISTARIH)
    FROM (VALUES
     (N'LNV-2024-0001', N'RAM modülü temassız',          N'RAM yuvasında oksitlenme tespit edildi.',            800,  750,  N'RAM ve yuva temizlendi, modül yeniden takıldı, stres testi yapıldı.'),
     (N'SMS-A55-1002',  N'Batarya şişmiş',               N'Batarya ömrünü tamamlamış, değişim gerekli.',        1500, NULL, N'Orijinal batarya siparişi verildi.'),
     (N'LG-55UQ-3003',  N'Panel LED aydınlatma arızası',  N'LED barlardan ikisi yanmıyor.',                      3500, NULL, N'LED bar seti tedarikçiden bekleniyor.'),
     (N'ARC-9KG-4004',  N'Su giriş valfi arızalı',        N'Valf bobini açık devre.',                            900,  850,  N'Su giriş valfi değiştirildi, sızdırmazlık testi yapıldı.'),
     (N'HP-LJ-5005',    N'Fırın (fuser) ünitesi aşınmış', N'Fuser filmi yırtık, kağıt alma makarası aşınmış.',    1800, 1750, N'Fuser ünitesi ve kağıt alma makarası değiştirildi.'),
     (N'APL-15-6006',   N'Ekran ve dokunmatik panel kırık',N'Ön cam ve OLED panel hasarlı.',                     9000, NULL, N'Ekran değişimi için müşteri onayı alındı.'),
     (N'ASS-R7-8008',   N'Aşırı ısınma',                  N'Fan tozla dolu, termal macun kurumuş.',              700,  650,  N'Fan temizliği ve termal macun yenileme yapıldı.'),
     (N'PHL-KM-1010',   N'Kireçlenme ve conta yıpranması',N'Su haznesi contası yıpranmış, rezistans kireçli.',    600,  550,  N'Kireç sökme yapıldı, conta değiştirildi.'),
     (N'LNV-2024-0011', N'Sıvı teması – klavye arızası',  N'Klavye devresi sıvıdan zarar görmüş.',               2200, NULL, N'Yeni klavye sipariş edildi.'),
     (N'SMS-QL-1212',   N'Güç kartı arızası',             N'Güç kartında şişmiş kondansatörler var.',            2500, NULL, N'Kondansatör değişimi yapılıyor.')
    ) v(SERINO, SORUN, ACIKLAMA, ONF, NETF, ISLEM)
    JOIN dbo.TBLURUNKABUL k ON k.SERINO = v.SERINO;

    -- Durum geçmişi (müşterinin web sitesinde göreceği satırlar)
    INSERT INTO dbo.TBLURUNTAKIP (URUN, ISLEMID, DURUM, TARIH)
    SELECT k.URUN, k.ISLEMID, v.DURUM, DATEADD(DAY, v.GUNSONRA, k.GELISTARIH)
    FROM (VALUES
     (N'LNV-2024-0001', N'Arıza tespit edildi, onarıma başlandı.', 1),
     (N'LNV-2024-0001', N'Onarım tamamlandı.', 3),
     (N'LNV-2024-0001', N'Ürün müşteriye teslim edildi.', 4),
     (N'SMS-A55-1002',  N'Arıza tespit edildi: batarya değişimi gerekli.', 1),
     (N'LG-55UQ-3003',  N'Arıza tespit edildi, yedek parça sipariş edildi.', 1),
     (N'ARC-9KG-4004',  N'Arıza tespit edildi, onarıma başlandı.', 1),
     (N'ARC-9KG-4004',  N'Onarım tamamlandı, teslim için hazır.', 5),
     (N'HP-LJ-5005',    N'Arıza tespit edildi, onarıma başlandı.', 1),
     (N'HP-LJ-5005',    N'Ürün müşteriye teslim edildi.', 5),
     (N'APL-15-6006',   N'Arıza tespit edildi, müşteri onayı alındı.', 1),
     (N'ASS-R7-8008',   N'Onarım tamamlandı, teslim için hazır.', 4),
     (N'PHL-KM-1010',   N'Ürün müşteriye teslim edildi.', 5),
     (N'LNV-2024-0011', N'Arıza tespit edildi, parça bekleniyor.', 1),
     (N'SMS-QL-1212',   N'Arıza tespit edildi, onarıma başlandı.', 1)
    ) v(SERINO, DURUM, GUNSONRA)
    JOIN dbo.TBLURUNKABUL k ON k.SERINO = v.SERINO;
END
GO

/* ---------- Satışlar (tetikleyici stoktan düşer) ----------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.TBLURUNHAREKET)
INSERT INTO dbo.TBLURUNHAREKET (URUN, MUSTERI, PERSONEL, TARIH, ADET, FIYAT, SERINO)
SELECT u.ID, c.ID, p.ID, DATEADD(DAY, -v.GUN, CAST(GETDATE() AS date)), v.ADET, u.SATISFIYAT * v.ADET, v.SERINO
FROM (VALUES
 (N'Akıllı Telefon Galaxy A55',    N'Selin', 25, 1, N'SMS-A55-2001'),
 (N'Dizüstü Bilgisayar 15.6" i5',  N'Hasan', 21, 2, N'LNV-2024-2002'),
 (N'Robot Süpürge',                N'Can',   16, 1, N'XMI-RS-2003'),
 (N'55" 4K Smart TV',              N'Gizem', 10, 1, N'LG-55UQ-2004'),
 (N'Lazer Yazıcı',                 N'Burak',  7, 3, N'HP-LJ-2005'),
 (N'Akıllı Telefon Redmi Note 13', N'Ali',    2, 1, N'XMI-RN-2006')
) v(URUNAD, CARIAD, GUN, ADET, SERINO)
JOIN dbo.TBLURUN u ON u.AD = v.URUNAD
JOIN dbo.TBLCARI c ON c.AD = v.CARIAD
JOIN dbo.TBLPERSONEL p ON p.AD = N'Zeynep';
GO


SELECT 'TBLURUN' AS TABLO, COUNT(*) AS KAYIT FROM dbo.TBLURUN
UNION ALL SELECT 'TBLURUNKABUL', COUNT(*) FROM dbo.TBLURUNKABUL
UNION ALL SELECT 'TBLARIZADETAY', COUNT(*) FROM dbo.TBLARIZADETAY
UNION ALL SELECT 'TBLURUNTAKIP', COUNT(*) FROM dbo.TBLURUNTAKIP
UNION ALL SELECT 'TBLURUNHAREKET', COUNT(*) FROM dbo.TBLURUNHAREKET;
PRINT N'02 SCRIPTİ TAMAMLANDI.';
GO
