# Teknik Servis ve Ürün Takip Sistemi

C# ve DevExpress ile geliştirilmiş teknik servis yönetim sistemi. Proje bir masaüstü uygulaması ile bir müşteri web sitesinden oluşur. Arıza tahmini için yerel bir yapay zekâ modeli içerir; bu model internet veya API kullanmaz.

## Modüller
- Servis: arıza kabul (hızlı müşteri/ürün ekleme), servis takibi (durum filtreleri, gecikme, Kanban panosu), arıza ve işlem detayı, takip geçmişi, QR kod
- Kayıtlar: ürünler, kategoriler, müşteriler, personel, departmanlar, notlar (kart ve tablo görünümü)
- Satış ve finans: satış (stok, tetikleyici ile düşer), fatura (ana-detay), giderler
- Raporlar: 8 rapor (XtraReports), PDF ve Excel çıktısı, marka ve kategori grafikleri
- Bildirimler: mail (Gmail SMTP), SMS (simülasyon), web mesajları, sistem uyarıları
- AI asistanı: Naive Bayes + TF-IDF ile arıza nedeni tahmini ve benzer vaka bulma
- Web sitesi (ASP.NET Web Forms): seri numarası ile cihaz sorgulama, ürün vitrini, iletişim formu

## Gereksinimler
- Windows, Visual Studio 2022/2026 (".NET masaüstü" ve "ASP.NET ve web geliştirme" iş yükleri)
- .NET Framework 4.8
- SQL Server Express (örnek adı `SQLEXPRESS`)
- DevExpress WinForms 26.1 (masaüstü projesini derlemek için)

## Kurulum
1. SQL Server Management Studio'da `Veritabani/01_Asama1_Veritabani.sql` ve ardından `Veritabani/02_Ornek_Veri_Tamamlama.sql` dosyasını çalıştırın. Bu adım `DbTeknikServis` veritabanını oluşturur.
2. SQL Server örneğinizin adı `SQLEXPRESS` değilse bağlantı ayarını değiştirin: masaüstü için `TeknikServis/App.config`, web için `TeknikServisWeb/Web.config`.
3. `TeknikServis.slnx` dosyasını Visual Studio'da açın. Eksik NuGet paketleri (EntityFramework) otomatik geri yüklenir.
4. Masaüstü uygulamasını başlatın. Test girişi: `admin` / `admin123`.
5. Web sitesi için `TeknikServisWeb` projesini başlatın. Site http://localhost:44380 adresinde açılır.

## Güvenlik
- Kullanıcı şifreleri SHA-256 özeti olarak saklanır.
- Mail şifresi kaynak kodda ve veritabanında tutulmaz. Program içinden girilir ve Windows DPAPI ile şifreli olarak `%AppData%` altında saklanır.
- Web sitesindeki tüm sorgular parametrelidir.

Kaynak: Murat Yücedağ - "C# ile DevExpress'de Teknik Servis ve Ürün Takip Sistemi" (Udemy). Kurs modülleri temel alınarak geliştirilmiştir.
