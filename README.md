# Soru - Cevap Portalı

İnternet Programcılığı I Dersi Vize Projesi

Bu proje, ASP.NET Core MVC ve Entity Framework Core kullanılarak hazırlanmış bir Soru-Cevap Portalı uygulamasıdır.

## Özellikler

- **Veritabanı:** SQL Server LocalDB, Code-First yaklaşımı ve Migration
- **Mimari:** Repository Deseni (Generic Repository ve amaca özel Repository sınıfları)
- **Arayüz:** 
  - Genel kullanıcılar için ana sayfa, kategori bazlı filtreleme ve soru detay ekranları
  - Yönetici paneli için Bootstrap tabanlı SB Admin 2 şablonu (`Areas/Admin`)
- **Oturum ve Yetkilendirme:** Cookie bazlı kimlik doğrulama
- **AJAX:** Yönetici panelinde sorular için sayfa yenilenmeden dinamik arama ve kategori filtreleme
- **Validasyon:** ViewModel yapıları ve form doğrulama kontrolleri

## Sayfalar

- `/` : Ana sayfa ve soru listesi
- `/Home/Detail/{id}` : Soru detay sayfası ve cevaplar
- `/Admin` : Yönetim paneli (Giriş yapılmamışsa `/Account/Login` sayfasına yönlendirir)
- `/Admin/Questions` : Soru yönetimi (Ekleme, Düzenleme, Silme, AJAX ile Arama)
- `/Admin/Answers` : Cevap yönetimi (Ekleme, Silme, Soruya göre filtreleme)
- `/Admin/Categories` : Kategori yönetimi (Ekleme, Silme)

## Kurulum ve Çalıştırma

1. Çözüm dosyasını (`SoruCevapPortal.slnx`) Visual Studio 2022 ile açın.
2. Yönetici girişi için kullanıcı bilgilerini tanımlayın:
   ```powershell
   dotnet user-secrets set "Admin:Username" "admin" --project .\SoruCevapPortal.csproj
   dotnet user-secrets set "Admin:Password" "Admin!2026" --project .\SoruCevapPortal.csproj
   ```
3. Projeyi çalıştırın (`F5`). İlk çalıştırmada veritabanı migration'ları otomatik uygulanır ve örnek veriler yüklenir.
