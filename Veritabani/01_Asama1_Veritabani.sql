/* =====================================================================
   AŞAMA 1 – Veritabanı düzeltmeleri ve eklemeler
   Veritabanı : DbTeknikServis  (.\SQLEXPRESS)
   Not        : Script tekrar çalıştırılabilir (idempotent). Mevcut veriler korunur.
   ===================================================================== */
USE DbTeknikServis;
GO
SET NOCOUNT ON;
GO

/* ---------- 1) YANLIŞ FATURA İLİŞKİSİNİ DÜZELT -------------------------
   Eski ilişki TBLFATURADETAY.FATURADETAYID (kendi kimliği) üzerindeydi.
   Doğrusu: TBLFATURADETAY.FATURAID -> TBLFATURABILGI.ID                  */
DECLARE @fk sysname, @sql nvarchar(max);
SELECT @fk = fk.name
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
WHERE fk.parent_object_id = OBJECT_ID(N'dbo.TBLFATURADETAY')
  AND COL_NAME(fkc.parent_object_id, fkc.parent_column_id) = N'FATURADETAYID';
IF @fk IS NOT NULL
BEGIN
    SET @sql = N'ALTER TABLE dbo.TBLFATURADETAY DROP CONSTRAINT ' + QUOTENAME(@fk);
    EXEC (@sql);
    PRINT N'Hatalı fatura ilişkisi kaldırıldı: ' + @fk;
END
GO

/* ---------- 2) ADMIN ŞİFRELERİNİ SHA-256 ÖZETİNE ÇEVİR ----------------- */
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_NAME = 'TBLADMIN' AND COLUMN_NAME = 'SIFRE' AND DATA_TYPE = 'varchar')
BEGIN
    ALTER TABLE dbo.TBLADMIN ALTER COLUMN SIFRE varchar(64) NULL;
    EXEC (N'UPDATE dbo.TBLADMIN
            SET SIFRE = CONVERT(varchar(64), HASHBYTES(''SHA2_256'', SIFRE), 2)
            WHERE SIFRE IS NOT NULL AND LEN(SIFRE) < 64;');
    PRINT N'Mevcut admin şifreleri SHA-256 özetine çevrildi.';
END
GO

/* ---------- 3) TÜRKÇE KARAKTER DESTEĞİ: varchar/char -> nvarchar/nchar -- */
ALTER TABLE dbo.TBLADMIN       ALTER COLUMN KULLANICIAD   nvarchar(20)  NULL;
ALTER TABLE dbo.TBLADMIN       ALTER COLUMN SIFRE         nvarchar(64)  NULL;
ALTER TABLE dbo.TBLARIZADETAY  ALTER COLUMN SORUN         nvarchar(250) NULL;
ALTER TABLE dbo.TBLARIZADETAY  ALTER COLUMN ACIKLAMA      nvarchar(250) NULL;
ALTER TABLE dbo.TBLARIZADETAY  ALTER COLUMN ISLEMLER      nvarchar(500) NULL;
ALTER TABLE dbo.TBLCARI        ALTER COLUMN AD            nvarchar(30)  NULL;
ALTER TABLE dbo.TBLCARI        ALTER COLUMN SOYAD         nvarchar(30)  NULL;
ALTER TABLE dbo.TBLCARI        ALTER COLUMN TELEFON       nvarchar(20)  NULL;
ALTER TABLE dbo.TBLCARI        ALTER COLUMN MAIL          nvarchar(50)  NULL;
ALTER TABLE dbo.TBLCARI        ALTER COLUMN IL            nvarchar(20)  NULL;
ALTER TABLE dbo.TBLCARI        ALTER COLUMN ILCE          nvarchar(30)  NULL;
ALTER TABLE dbo.TBLCARI        ALTER COLUMN BANKA         nvarchar(50)  NULL;
ALTER TABLE dbo.TBLCARI        ALTER COLUMN VERGIDAIRESI  nvarchar(50)  NULL;
ALTER TABLE dbo.TBLCARI        ALTER COLUMN VERGINO       nvarchar(50)  NULL;
ALTER TABLE dbo.TBLCARI        ALTER COLUMN STATU         nvarchar(50)  NULL;
ALTER TABLE dbo.TBLCARI        ALTER COLUMN ADRES         nvarchar(250) NULL;
ALTER TABLE dbo.TBLDEPARTMAN   ALTER COLUMN AD            nvarchar(50)  NULL;
ALTER TABLE dbo.TBLDEPARTMAN   ALTER COLUMN ACIKLAMA      nvarchar(100) NULL;
ALTER TABLE dbo.TBLFATURABILGI ALTER COLUMN SERI          nchar(1)      NULL;
ALTER TABLE dbo.TBLFATURABILGI ALTER COLUMN SIRANO        nvarchar(6)   NULL;
ALTER TABLE dbo.TBLFATURABILGI ALTER COLUMN SAAT          nchar(5)      NULL;
ALTER TABLE dbo.TBLFATURABILGI ALTER COLUMN VERGIDAIRE    nvarchar(50)  NULL;
ALTER TABLE dbo.TBLFATURADETAY ALTER COLUMN URUN          nvarchar(50)  NULL;
ALTER TABLE dbo.TBLGIDER       ALTER COLUMN GIDERACIKLAMA nvarchar(50)  NULL;
ALTER TABLE dbo.TBLKATEGORI    ALTER COLUMN AD            nvarchar(30)  NULL;
ALTER TABLE dbo.TBLNOTLARIM    ALTER COLUMN BASLIK        nvarchar(50)  NULL;
ALTER TABLE dbo.TBLNOTLARIM    ALTER COLUMN ICERIK        nvarchar(500) NULL;
ALTER TABLE dbo.TBLPERSONEL    ALTER COLUMN AD            nvarchar(30)  NULL;
ALTER TABLE dbo.TBLPERSONEL    ALTER COLUMN SOYAD         nvarchar(30)  NULL;
ALTER TABLE dbo.TBLPERSONEL    ALTER COLUMN FOTOGRAF      nvarchar(100) NULL;
ALTER TABLE dbo.TBLPERSONEL    ALTER COLUMN MAIL          nvarchar(50)  NULL;
ALTER TABLE dbo.TBLPERSONEL    ALTER COLUMN TELEFON       nvarchar(20)  NULL;
ALTER TABLE dbo.TBLURUN        ALTER COLUMN AD            nvarchar(50)  NULL;
ALTER TABLE dbo.TBLURUN        ALTER COLUMN MARKA         nvarchar(30)  NULL;
ALTER TABLE dbo.TBLURUNTAKIP   ALTER COLUMN DURUM         nvarchar(250) NULL;
ALTER TABLE dbo.TBLURUNTAKIP   ALTER COLUMN TAKIPKODU     nchar(5)      NULL;
PRINT N'Metin kolonları nvarchar yapıldı.';
GO

/* ---------- 4) TBLURUNTAKIP.TARIH : int -> smalldatetime ---------------- */
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_NAME = 'TBLURUNTAKIP' AND COLUMN_NAME = 'TARIH' AND DATA_TYPE = 'int')
BEGIN
    ALTER TABLE dbo.TBLURUNTAKIP DROP COLUMN TARIH;
    ALTER TABLE dbo.TBLURUNTAKIP ADD TARIH smalldatetime NULL;
    PRINT N'TBLURUNTAKIP.TARIH tarih tipine çevrildi.';
END
GO

/* ---------- 5) YENİ KOLONLAR ------------------------------------------- */
IF COL_LENGTH('dbo.TBLURUNKABUL', 'SERINO') IS NULL
    ALTER TABLE dbo.TBLURUNKABUL ADD SERINO nvarchar(30) NULL;
IF COL_LENGTH('dbo.TBLURUNKABUL', 'ARIZA') IS NULL
    ALTER TABLE dbo.TBLURUNKABUL ADD ARIZA nvarchar(500) NULL;
IF COL_LENGTH('dbo.TBLURUNKABUL', 'DURUM') IS NULL
    ALTER TABLE dbo.TBLURUNKABUL ADD DURUM nvarchar(30) NULL
        CONSTRAINT DF_TBLURUNKABUL_DURUM DEFAULT (N'Kabul Edildi') WITH VALUES;
IF COL_LENGTH('dbo.TBLARIZADETAY', 'TARIH') IS NULL
    ALTER TABLE dbo.TBLARIZADETAY ADD TARIH smalldatetime NULL
        CONSTRAINT DF_TBLARIZADETAY_TARIH DEFAULT (GETDATE()) WITH VALUES;
IF COL_LENGTH('dbo.TBLURUNHAREKET', 'SERINO') IS NULL
    ALTER TABLE dbo.TBLURUNHAREKET ADD SERINO nvarchar(30) NULL;
IF COL_LENGTH('dbo.TBLURUNTAKIP', 'ISLEMID') IS NULL
    ALTER TABLE dbo.TBLURUNTAKIP ADD ISLEMID int NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_TBLURUNKABUL_SERINO')
    CREATE INDEX IX_TBLURUNKABUL_SERINO ON dbo.TBLURUNKABUL(SERINO);
GO

/* ---------- 6) YENİ TABLOLAR ------------------------------------------- */
IF OBJECT_ID(N'dbo.TBLILLER') IS NULL
    CREATE TABLE dbo.TBLILLER (
        ID tinyint NOT NULL CONSTRAINT PK_TBLILLER PRIMARY KEY,
        AD nvarchar(20) NULL);

IF OBJECT_ID(N'dbo.TBLMESAJ') IS NULL
    CREATE TABLE dbo.TBLMESAJ (
        ID      int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TBLMESAJ PRIMARY KEY,
        ADSOYAD nvarchar(60)   NULL,
        MAIL    nvarchar(60)   NULL,
        KONU    nvarchar(100)  NULL,
        MESAJ   nvarchar(1000) NULL,
        TARIH   smalldatetime  NULL CONSTRAINT DF_TBLMESAJ_TARIH  DEFAULT (GETDATE()),
        OKUNDU  bit            NULL CONSTRAINT DF_TBLMESAJ_OKUNDU DEFAULT (0));

IF OBJECT_ID(N'dbo.TBLBILDIRIM') IS NULL      -- gönderilen mail / SMS kayıtları
    CREATE TABLE dbo.TBLBILDIRIM (
        ID       int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TBLBILDIRIM PRIMARY KEY,
        TUR      nvarchar(10)   NULL,      -- MAIL / SMS
        ALICI    nvarchar(100)  NULL,
        KONU     nvarchar(150)  NULL,
        ICERIK   nvarchar(2000) NULL,
        TARIH    smalldatetime  NULL CONSTRAINT DF_TBLBILDIRIM_TARIH DEFAULT (GETDATE()),
        BASARILI bit            NULL,
        HATA     nvarchar(500)  NULL);

IF OBJECT_ID(N'dbo.TBLAIANALIZ') IS NULL      -- yapay zekâ analiz geçmişi
    CREATE TABLE dbo.TBLAIANALIZ (
        ID      int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TBLAIANALIZ PRIMARY KEY,
        ISLEMID int            NULL,
        GIRDI   nvarchar(1000) NULL,
        CEVAP   nvarchar(max)  NULL,
        MODEL   nvarchar(50)   NULL,
        TARIH   smalldatetime  NULL CONSTRAINT DF_TBLAIANALIZ_TARIH DEFAULT (GETDATE()));
GO

/* ---------- 7) İLİŞKİLER (FOREIGN KEY) ---------------------------------- */
-- Bağlantısız (yetim) kayıtları temizle, sonra ilişkiyi kur
UPDATE d SET FATURAID = NULL FROM dbo.TBLFATURADETAY d
WHERE d.FATURAID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.TBLFATURABILGI f WHERE f.ID = d.FATURAID);
UPDATE a SET ISLEMID = NULL FROM dbo.TBLARIZADETAY a
WHERE a.ISLEMID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.TBLURUNKABUL k WHERE k.ISLEMID = a.ISLEMID);
UPDATE t SET ISLEMID = NULL FROM dbo.TBLURUNTAKIP t
WHERE t.ISLEMID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.TBLURUNKABUL k WHERE k.ISLEMID = t.ISLEMID);

IF OBJECT_ID(N'dbo.FK_TBLFATURADETAY_TBLFATURABILGI') IS NULL
    ALTER TABLE dbo.TBLFATURADETAY ADD CONSTRAINT FK_TBLFATURADETAY_TBLFATURABILGI
        FOREIGN KEY (FATURAID) REFERENCES dbo.TBLFATURABILGI(ID) ON DELETE CASCADE;
IF OBJECT_ID(N'dbo.FK_TBLARIZADETAY_TBLURUNKABUL') IS NULL
    ALTER TABLE dbo.TBLARIZADETAY ADD CONSTRAINT FK_TBLARIZADETAY_TBLURUNKABUL
        FOREIGN KEY (ISLEMID) REFERENCES dbo.TBLURUNKABUL(ISLEMID) ON DELETE CASCADE;
IF OBJECT_ID(N'dbo.FK_TBLURUNTAKIP_TBLURUNKABUL') IS NULL
    ALTER TABLE dbo.TBLURUNTAKIP ADD CONSTRAINT FK_TBLURUNTAKIP_TBLURUNKABUL
        FOREIGN KEY (ISLEMID) REFERENCES dbo.TBLURUNKABUL(ISLEMID) ON DELETE CASCADE;
IF OBJECT_ID(N'dbo.FK_TBLAIANALIZ_TBLURUNKABUL') IS NULL
    ALTER TABLE dbo.TBLAIANALIZ ADD CONSTRAINT FK_TBLAIANALIZ_TBLURUNKABUL
        FOREIGN KEY (ISLEMID) REFERENCES dbo.TBLURUNKABUL(ISLEMID) ON DELETE CASCADE;
PRINT N'İlişkiler kuruldu.';
GO

/* ---------- 8) TETİKLEYİCİLER (TRIGGER) ---------------------------------- */
-- Satış yapılınca stok düşer; stok yetersizse işlem geri alınır
CREATE OR ALTER TRIGGER dbo.TRG_URUNHAREKET_STOKDUSUR
ON dbo.TBLURUNHAREKET
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE u SET u.STOK = ISNULL(u.STOK, 0) - x.TOPLAM
    FROM dbo.TBLURUN u
    JOIN (SELECT URUN, SUM(ISNULL(ADET, 0)) AS TOPLAM FROM inserted GROUP BY URUN) x ON x.URUN = u.ID;

    IF EXISTS (SELECT 1 FROM dbo.TBLURUN u JOIN inserted i ON i.URUN = u.ID WHERE u.STOK < 0)
        THROW 50001, N'Yetersiz stok: satış adedi mevcut stoktan fazla.', 1;
END
GO

-- Servis kaydı açılınca veya durumu değişince takip geçmişine otomatik satır eklenir
CREATE OR ALTER TRIGGER dbo.TRG_URUNKABUL_TAKIP
ON dbo.TBLURUNKABUL
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.TBLURUNTAKIP (URUN, ISLEMID, DURUM, TARIH)
    SELECT i.URUN, i.ISLEMID,
           CASE WHEN d.ISLEMID IS NULL THEN N'Ürün servise kabul edildi.'
                ELSE N'Durum güncellendi: ' + ISNULL(i.DURUM, N'-') END,
           GETDATE()
    FROM inserted i
    LEFT JOIN deleted d ON d.ISLEMID = i.ISLEMID
    WHERE d.ISLEMID IS NULL OR ISNULL(d.DURUM, N'') <> ISNULL(i.DURUM, N'');
END
GO

/* ---------- 9) SAKLI YORDAMLAR (STORED PROCEDURE) ------------------------ */
-- Web sitesi: seri numarasına göre servis durumu ve geçmişi
CREATE OR ALTER PROCEDURE dbo.SP_SERINO_SORGULA
    @SERINO nvarchar(30)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.TARIH, t.DURUM AS ACIKLAMA, k.DURUM AS GUNCELDURUM,
           u.AD AS URUNAD, u.MARKA, k.GELISTARIH, k.CIKISTARIHI
    FROM dbo.TBLURUNKABUL k
    JOIN dbo.TBLURUNTAKIP t ON t.ISLEMID = k.ISLEMID
    LEFT JOIN dbo.TBLURUN u ON u.ID = k.URUN
    WHERE k.SERINO = @SERINO
    ORDER BY t.TARIH DESC, t.TAKIPID DESC;
END
GO

-- İstatistik: her kategoride kaç ürün var
CREATE OR ALTER PROCEDURE dbo.SP_KATEGORI_URUN_SAYILARI
AS
BEGIN
    SET NOCOUNT ON;
    SELECT k.AD AS KATEGORI, COUNT(u.ID) AS ADET
    FROM dbo.TBLKATEGORI k
    LEFT JOIN dbo.TBLURUN u ON u.KATEGORI = k.ID
    GROUP BY k.AD
    ORDER BY ADET DESC;
END
GO

/* =====================================================================
   10) ÖRNEK VERİLER – yalnızca ilgili tablo boşsa eklenir
   ===================================================================== */

-- Varsayılan yönetici (şifre özeti SHA-256; ilk girişten sonra değiştirin)
IF NOT EXISTS (SELECT 1 FROM dbo.TBLADMIN)
    INSERT INTO dbo.TBLADMIN (KULLANICIAD, SIFRE)
    VALUES (N'admin', N'240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TBLILLER)
INSERT INTO dbo.TBLILLER (ID, AD) VALUES
(1,N'Adana'),(2,N'Adıyaman'),(3,N'Afyonkarahisar'),(4,N'Ağrı'),(5,N'Amasya'),(6,N'Ankara'),(7,N'Antalya'),
(8,N'Artvin'),(9,N'Aydın'),(10,N'Balıkesir'),(11,N'Bilecik'),(12,N'Bingöl'),(13,N'Bitlis'),(14,N'Bolu'),
(15,N'Burdur'),(16,N'Bursa'),(17,N'Çanakkale'),(18,N'Çankırı'),(19,N'Çorum'),(20,N'Denizli'),(21,N'Diyarbakır'),
(22,N'Edirne'),(23,N'Elazığ'),(24,N'Erzincan'),(25,N'Erzurum'),(26,N'Eskişehir'),(27,N'Gaziantep'),(28,N'Giresun'),
(29,N'Gümüşhane'),(30,N'Hakkari'),(31,N'Hatay'),(32,N'Isparta'),(33,N'Mersin'),(34,N'İstanbul'),(35,N'İzmir'),
(36,N'Kars'),(37,N'Kastamonu'),(38,N'Kayseri'),(39,N'Kırklareli'),(40,N'Kırşehir'),(41,N'Kocaeli'),(42,N'Konya'),
(43,N'Kütahya'),(44,N'Malatya'),(45,N'Manisa'),(46,N'Kahramanmaraş'),(47,N'Mardin'),(48,N'Muğla'),(49,N'Muş'),
(50,N'Nevşehir'),(51,N'Niğde'),(52,N'Ordu'),(53,N'Rize'),(54,N'Sakarya'),(55,N'Samsun'),(56,N'Siirt'),
(57,N'Sinop'),(58,N'Sivas'),(59,N'Tekirdağ'),(60,N'Tokat'),(61,N'Trabzon'),(62,N'Tunceli'),(63,N'Şanlıurfa'),
(64,N'Uşak'),(65,N'Van'),(66,N'Yozgat'),(67,N'Zonguldak'),(68,N'Aksaray'),(69,N'Bayburt'),(70,N'Karaman'),
(71,N'Kırıkkale'),(72,N'Batman'),(73,N'Şırnak'),(74,N'Bartın'),(75,N'Ardahan'),(76,N'Iğdır'),(77,N'Yalova'),
(78,N'Karabük'),(79,N'Kilis'),(80,N'Osmaniye'),(81,N'Düzce');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TBLKATEGORI)
INSERT INTO dbo.TBLKATEGORI (AD) VALUES
(N'Bilgisayar'),(N'Telefon'),(N'Tablet'),(N'Televizyon'),(N'Beyaz Eşya'),(N'Küçük Ev Aletleri'),(N'Yazıcı');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TBLURUN)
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
JOIN dbo.TBLKATEGORI k ON k.AD = v.KAT;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TBLDEPARTMAN)
INSERT INTO dbo.TBLDEPARTMAN (AD, ACIKLAMA) VALUES
(N'Teknik Servis', N'Arıza tespiti, onarım ve bakım işlemleri'),
(N'Satış',         N'Ürün satışı ve müşteri ilişkileri'),
(N'Muhasebe',      N'Fatura, gider ve ödeme takibi'),
(N'Yönetim',       N'Şirket yönetimi ve raporlama'),
(N'Depo',          N'Stok ve yedek parça yönetimi');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TBLPERSONEL)
INSERT INTO dbo.TBLPERSONEL (AD, SOYAD, DEPARTMAN, MAIL, TELEFON)
SELECT v.AD, v.SOYAD, d.ID, v.MAIL, v.TEL
FROM (VALUES
 (N'Ahmet', N'Yılmaz', N'Teknik Servis', N'ahmet.yilmaz@example.com', N'0555 000 00 01'),
 (N'Mehmet',N'Kaya',   N'Teknik Servis', N'mehmet.kaya@example.com',  N'0555 000 00 02'),
 (N'Emre',  N'Şahin',  N'Teknik Servis', N'emre.sahin@example.com',   N'0555 000 00 03'),
 (N'Zeynep',N'Demir',  N'Satış',         N'zeynep.demir@example.com', N'0555 000 00 04'),
 (N'Ayşe',  N'Çelik',  N'Muhasebe',      N'ayse.celik@example.com',   N'0555 000 00 05'),
 (N'Elif',  N'Arslan', N'Yönetim',       N'elif.arslan@example.com',  N'0555 000 00 06')
) v(AD, SOYAD, DEP, MAIL, TEL)
JOIN dbo.TBLDEPARTMAN d ON d.AD = v.DEP;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TBLCARI)
INSERT INTO dbo.TBLCARI (AD, SOYAD, TELEFON, MAIL, IL, ILCE, BANKA, VERGIDAIRESI, VERGINO, STATU, ADRES) VALUES
(N'Ali',    N'Öztürk', N'0532 100 10 01', N'ali.ozturk@example.com',   N'Elazığ',   N'Merkez',     N'Ziraat Bankası', N'Harput',     N'1111111111', N'Bireysel', N'Cumhuriyet Mah. No:12'),
(N'Fatma',  N'Koç',    N'0532 100 10 02', N'fatma.koc@example.com',    N'İstanbul', N'Kadıköy',    N'İş Bankası',     N'Kadıköy',    N'2222222222', N'Bireysel', N'Moda Cad. No:5'),
(N'Hasan',  N'Aydın',  N'0532 100 10 03', N'hasan.aydin@example.com',  N'Ankara',   N'Çankaya',    N'Garanti BBVA',   N'Çankaya',    N'3333333333', N'Kurumsal', N'Atatürk Blv. No:101'),
(N'Merve',  N'Yıldız', N'0532 100 10 04', N'merve.yildiz@example.com', N'İzmir',    N'Bornova',    N'Akbank',         N'Bornova',    N'4444444444', N'Bireysel', N'Kazımdirik Mah. No:8'),
(N'Burak',  N'Polat',  N'0532 100 10 05', N'burak.polat@example.com',  N'Elazığ',   N'Merkez',     N'Halkbank',       N'Hazar',      N'5555555555', N'Kurumsal', N'Üniversite Mah. No:3'),
(N'Selin',  N'Aksoy',  N'0532 100 10 06', N'selin.aksoy@example.com',  N'Bursa',    N'Nilüfer',    N'Yapı Kredi',     N'Nilüfer',    N'6666666666', N'Bireysel', N'FSM Blv. No:44'),
(N'Can',    N'Erdem',  N'0532 100 10 07', N'can.erdem@example.com',    N'Malatya',  N'Battalgazi', N'Vakıfbank',      N'Battalgazi', N'7777777777', N'Bireysel', N'İnönü Cad. No:19'),
(N'Gizem',  N'Kurt',   N'0532 100 10 08', N'gizem.kurt@example.com',   N'Antalya',  N'Muratpaşa',  N'QNB',            N'Muratpaşa',  N'8888888888', N'Kurumsal', N'Lara Cad. No:77');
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

/* ---------- Faturalar ---------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.TBLFATURABILGI)
BEGIN
    INSERT INTO dbo.TBLFATURABILGI (SERI, SIRANO, TARIH, SAAT, VERGIDAIRE, CARI, PERSONEL)
    SELECT v.SERI, v.SIRANO, DATEADD(DAY, -v.GUN, CAST(GETDATE() AS date)), v.SAAT, c.VERGIDAIRESI, c.ID, p.ID
    FROM (VALUES
     (N'A', N'000001', 21, N'10:30', N'Hasan'),
     (N'A', N'000002', 10, N'14:15', N'Gizem'),
     (N'B', N'000001',  7, N'11:00', N'Burak')
    ) v(SERI, SIRANO, GUN, SAAT, CARIAD)
    JOIN dbo.TBLCARI c ON c.AD = v.CARIAD
    JOIN dbo.TBLPERSONEL p ON p.AD = N'Ayşe';

    INSERT INTO dbo.TBLFATURADETAY (URUN, ADET, FIYAT, TUTAR, FATURAID)
    SELECT v.URUN, v.ADET, v.FIYAT, v.ADET * v.FIYAT, f.ID
    FROM (VALUES
     (N'A', N'000001', N'Dizüstü Bilgisayar 15.6" i5', 2, 22500),
     (N'A', N'000001', N'Kurulum Hizmeti',             1,   500),
     (N'A', N'000002', N'55" 4K Smart TV',             1, 25000),
     (N'A', N'000002', N'Duvar Askı Aparatı',          1,   750),
     (N'B', N'000001', N'Lazer Yazıcı',                3,  6000)
    ) v(SERI, SIRANO, URUN, ADET, FIYAT)
    JOIN dbo.TBLFATURABILGI f ON f.SERI = v.SERI AND f.SIRANO = v.SIRANO;
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TBLGIDER)
INSERT INTO dbo.TBLGIDER (GIDERACIKLAMA, TARIH, TUTAR) VALUES
(N'Dükkan Kirası',         DATEADD(DAY, -25, CAST(GETDATE() AS date)), 15000),
(N'Elektrik Faturası',     DATEADD(DAY, -18, CAST(GETDATE() AS date)),  2400),
(N'Yedek Parça Alımı',     DATEADD(DAY, -12, CAST(GETDATE() AS date)),  8700),
(N'İnternet Faturası',     DATEADD(DAY,  -5, CAST(GETDATE() AS date)),   650);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TBLNOTLARIM)
INSERT INTO dbo.TBLNOTLARIM (BASLIK, ICERIK, DURUM) VALUES
(N'LED bar siparişi',   N'LG-55UQ-3003 için LED bar seti tedarikçiden takip edilecek.', 0),
(N'Batarya stoğu',      N'Samsung A serisi batarya stoğu azaldı, sipariş verilecek.', 0),
(N'Haftalık toplantı',  N'Cuma 16:00 teknik ekip toplantısı.', 1);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TBLMESAJ)
INSERT INTO dbo.TBLMESAJ (ADSOYAD, MAIL, KONU, MESAJ, TARIH, OKUNDU) VALUES
(N'Kemal Uçar', N'kemal.ucar@example.com', N'Fiyat bilgisi', N'Laptop ekran değişimi için yaklaşık ücret öğrenebilir miyim?', DATEADD(DAY, -3, GETDATE()), 0),
(N'Derya Tan',  N'derya.tan@example.com',  N'Servis süresi', N'Çamaşır makinem için servis ne kadar sürer?',                  DATEADD(DAY, -1, GETDATE()), 0);
GO

/* ---------- KONTROL ------------------------------------------------------ */
SELECT 'TBLURUN' AS TABLO, COUNT(*) AS KAYIT FROM dbo.TBLURUN
UNION ALL SELECT 'TBLCARI', COUNT(*) FROM dbo.TBLCARI
UNION ALL SELECT 'TBLPERSONEL', COUNT(*) FROM dbo.TBLPERSONEL
UNION ALL SELECT 'TBLURUNKABUL', COUNT(*) FROM dbo.TBLURUNKABUL
UNION ALL SELECT 'TBLARIZADETAY', COUNT(*) FROM dbo.TBLARIZADETAY
UNION ALL SELECT 'TBLURUNTAKIP', COUNT(*) FROM dbo.TBLURUNTAKIP
UNION ALL SELECT 'TBLFATURADETAY', COUNT(*) FROM dbo.TBLFATURADETAY
UNION ALL SELECT 'TBLILLER', COUNT(*) FROM dbo.TBLILLER;
PRINT N'AŞAMA 1 SCRIPTİ BAŞARIYLA TAMAMLANDI.';
GO
