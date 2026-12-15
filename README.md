# Soru - Cevap Portalı

İnternet Programcılığı I Dersi Final Projesi

Bu proje, ASP.NET Core 8 MVC, Entity Framework Core, ASP.NET Core Identity ve SignalR kullanılarak geliştirilmiş profesyonel bir Soru-Cevap Portalı uygulamasıdır.

## Özellikler

- **Veritabanı & Mimari:** SQL Server LocalDB, Code-First yaklaşımı, EF Core Migration
- **Ayrıştırılmış Repository Katmanı (`Repositories/`):**
  - `IRepository<T>` / `Repository<T>` (Generic Repository)
  - `IQuestionRepository` / `QuestionRepository`
  - `IAnswerRepository` / `AnswerRepository`
  - `ICategoryRepository` / `CategoryRepository`
- **ASP.NET Core Identity & Rol Yönetimi:**
  - `AppUser` (`IdentityUser`) tabanlı üyelik sistemi, kayıt, giriş ve profil yönetimi
  - Cookie tabanlı oturum ve `[Authorize(Roles = "Admin")]` ile rol bazlı yetkilendirme
  - Yönetici panelinden **Rol Yönetimi** (`/Admin/Roles`) ve **Kullanıcı Rol Atama** (`/Admin/Users`)
- **Kullanıcı Arayüzü ve Kullanıcı Sayfaları:**
  - Modern Bootstrap 5 arayüzü, kategori filtreleme, sıralama (En Yeni / Popüler / Cevapsızlar) ve arama
  - Giriş yapan üyeler için **Soru Sor** (`/Questions/Ask`), **Sorularım** (`/Questions/MyQuestions`), soru düzenleme/silme, cevap yazma ve **En İyi Cevap** seçme
- **Yönetici Paneli & SignalR (`Areas/Admin`):**
  - Start Bootstrap **SB Admin 2** şablonu
  - Soru, Cevap, Kategori, Kullanıcı ve Rol yönetim sayfaları
  - Sorular sayfasında **AJAX (Fetch API)** ile sayfa yenilenmeden canlı arama ve filtreleme
  - **SignalR (`/hubs/admin`)** ile yeni soru ve cevap eklendiğinde yönetici panelinde anlık canlı bildirimler ve sayaç güncellemesi

## Kurulum ve Çalıştırma

1. Çözüm dosyasını (`SoruCevapPortal.slnx`) Visual Studio 2022 ile açın.
2. Projeyi çalıştırın (`F5`). İlk çalıştırmada migration'lar otomatik uygulanır; `Admin` ve `User` rolleri ile örnek veriler oluşturulur.
3. Varsayılan hesaplar:
   - **Yönetici:** `admin` / `Admin!2026` (veya User Secrets `Admin:Username` / `Admin:Password`)
   - **Örnek Üye:** `demo` / `Demo!2026`
