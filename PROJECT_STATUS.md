# PROJECT_STATUS — Teknik Servis ve Ürün Takip Sistemi

Son güncelleme: 08.12.2026 20:40 • Sunum: ~21.12.2026

## Ortam
- Windows 11, VS 2026 Community (v18), .NET Framework 4.8, C#
- SQL Server 2025 Express `.\SQLEXPRESS`, veritabanı `DbTeknikServis` (Windows kimlik doğrulaması)
- DevExpress WinForms 26.1.7 (deneme sürümü, 06.01.2027'ye kadar)
- Entity Framework 6.5.2 (Database First, EDMX), LINQ
- ASP.NET Web Forms (IIS Express, http://localhost:44380)
- Test girişi: admin / admin123 (veritabanında SHA-256 özeti tutulur)

## Çözüm yapısı
- Visual Studio'da başlangıç projesi: TeknikServis (masaüstü). Web için: TeknikServisWeb seç → Project → Set as Startup Project → Ctrl+F5
- `TeknikServis/` — masaüstü uygulaması (DevExpress WinForms)
  - `Formlar/` ekranlar, `Yardimcilar/` iş mantığı ve yardımcılar, `Kontroller/` özel çizilmiş arayüz parçaları
- `TeknikServisWeb/` — müşteri web sitesi (ASP.NET Web Forms + ADO.NET)
- `Veritabani/` — `01_Asama1_Veritabani.sql` (şema, tetikleyiciler, saklı yordamlar), `02_Ornek_Veri_Tamamlama.sql`

## Aşamalar
- [x] 0. Ortam kurulumu (DevExpress, SQL Server, Smart App Control kapatıldı)
- [x] 1. Veritabanı: FK düzeltmeleri, nvarchar, yeni tablolar (İller, Mesaj, Bildirim, AI Analiz), 2 tetikleyici, 2 saklı yordam
- [x] 2. EF modeli, giriş ekranı (SHA-256), modern ana pencere (sol menü + üst çubuk + gösterge paneli)
- [x] 3. Kayıt ekranları: ürün, kategori, müşteri, personel, departman, notlar
- [x] 4. Servis: arıza kabul, servis kayıtları (durum renkleri), servis detay (arıza + takip), QR kod
- [x] 5. Satış (tetikleyici ile stok düşme, silmede iade), fatura (ana-detay, kalem), gider — test edildi
- [x] 6-7. Raporlar: 8 rapor türü, XtraReport önizleme/yazdırma, PDF ve Excel, marka/kategori grafikleri, fatura yazdırma — test edildi
- [x] 8. Mail (Gmail SMTP, şifre DPAPI ile şifreli), SMS (simülasyon), bildirim merkezi (uyarılar + web mesajları + gönderim geçmişi) — SMS ve bildirimler test edildi; gerçek mail için kullanıcının Gmail uygulama şifresi gerekiyor
- [x] 10. AI modülü: kendi yerel modelimiz (API yok) — test edildi
- [x] 9. ASP.NET web sitesi: ana sayfa (vitrin + istatistik), seri no sorgulama (SP_SERINO_SORGULA), iletişim formu (TBLMESAJ) — test edildi
- [x] 11. Arayüz iyileştirmeleri — test edildi:
  - Açılır/kapanır sol menü (☰), tercih %AppData%\TeknikServis\menu.txt'de
  - Tablolarda sütunlar içeriğe göre genişler (Gorunum.Sigdir)
  - Yeni Servis Kaydı: Müşteri/Ürün kutusunda "+" ve listede olmayan isim yazınca hızlı ekleme (FrmHizliEkle)
  - Servis Kayıtları ayrı takip ekranı (FrmServisListesi): durum filtreleri + sayılar, gün/gecikme, hızlı durum güncelleme, mail/SMS, QR, Excel; Pano (Kanban) görünümü
  - Kart görünümleri (DevExpress TileView + HTML/CSS şablon, Yardimcilar/KartGorunumu.cs): Müşteriler, Ürünler, Personeller, Notlar; Kart/Tablo düğmesi
  - QR kod: Byte modu (web adresi içerdiği için)
- [x] Sunum rehberi (Claude Docs) + PROJECT_STATUS

## Yerel AI (kendi modelimiz)
- `Yardimcilar/YerelAi.cs`: Türkçe metin işleme (küçük harf, durak kelimeler, 4 harf kök) → Naive Bayes (Laplace, log olasılık, softmax T=2.0)
  + kategori çıkarımı (önce cihaz türü tahmin edilir) + TF-IDF/kosinüs ile benzer geçmiş kayıtlar.
- `Yardimcilar/ArizaBilgiBankasi.cs`: 21 arıza tanımı (7 kategori) = başlangıç eğitim verisi; model her açılışta DB'deki servis kayıtlarıyla yeniden eğitilir.
- Çıktı: olası nedenler (%), çözüm adımları, parçalar, süre, maliyet, aciliyet, güvenlik uyarısı, müşteriye mesaj; TBLAIANALIZ'e kaydedilir.
- Örnek: "Laptop çok ısınıyor, fan sesi yüksek..." → Aşırı ısınma %92.

## Önemli tasarım kararları
- Şifreler/anahtarlar kaynak kodda yok: mail şifresi `%AppData%\TeknikServis\ayarlar.dat` içinde Windows DPAPI ile şifreli.
- Stok düşme veritabanı tetikleyicisinde (TRG_URUNHAREKET_STOKDUSUR); yetersiz stokta THROW → uygulama anlaşılır mesaj gösterir.
- Servis durum değişince TRG_URUNKABUL_TAKIP otomatik takip satırı ekler; web sitesi bu geçmişi SP_SERINO_SORGULA ile gösterir.
- QR kod, web sorgu adresini (Sorgula.aspx?seri=...) içerir.
- Web sitesi parametreli ADO.NET sorguları kullanır (SQL injection'a karşı), çıktılar HTML-encode edilir.

## Test edilmeyen / kalan
- Gerçek Gmail gönderimi (kullanıcının uygulama şifresi programa girilmeli)
- Servis Takibi "Excel'e Aktar" (PDF rapor kaydı test edildi, aynı DevExpress altyapısı)
- GitHub: helinerdemir/TeknikServis (gizli) oluşturuldu, kod henüz yüklenmedi (kullanıcı erteledi)

## Bilinen notlar
- VS bazen otomasyon tıklamalarını kaçırıyor; DevExpress VS eklentilerinin bir kısmı Smart App Control kalıntısı yüzünden yüklenmiyor (kodu etkilemiyor).
- Diskte kullanılmayan eski dosyalar: Form1.*, sysdiagrams.cs, Yardimcilar/AiServisi.cs, Formlar/FrmAyarlar.* (projeye dahil değil).
