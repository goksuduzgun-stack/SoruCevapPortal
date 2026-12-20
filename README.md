# Soru - Cevap Portalı

İnternet Programcılığı I Dersi Final Projesi

ASP.NET Core MVC ve Entity Framework Core kullanılarak hazırlanmış Soru-Cevap Portalı uygulaması.

## Özellikler

- SQL Server veritabanı, Code-First yaklaşımı ve Migration yapısı
- Repository tasarım deseni (`QuestionRepository`, `AnswerRepository`, `CategoryRepository` ve Generic `Repository`)
- ASP.NET Core Identity üyelik sistemi ve Cookie tabanlı oturum yönetimi
- Rol yönetimi (Admin, User rolleri ve kullanıcıya rol atama)
- Genel kullanıcı arayüzü (soru sorma, cevap yazma, en iyi cevap seçme, kategori ve sıralama filtreleri, profil ve sorularım sayfaları)
- SB Admin 2 Bootstrap şablonlu yönetici paneli
- Yönetici panelinde AJAX ile sayfa yenilenmeden soru arama/filtreleme
- SignalR ile yeni soru ve cevaplar için yönetici panelinde anlık canlı bildirim

## Çalıştırma

1. `SoruCevapPortal.slnx` dosyasını Visual Studio 2022 ile açın.
2. Projeyi çalıştırın (`F5`). İlk açılışta veritabanı ve örnek kayıtlar otomatik oluşturulur.

## Giriş Bilgileri

- **Yönetici (Admin):**
  - Kullanıcı Adı: `admin`
  - Şifre: `Admin!2026`
- **Örnek Kullanıcı (Üye):**
  - Kullanıcı Adı: `demo`
  - Şifre: `Demo!2026`

## Proje Tanıtım Videosu

- YouTube: https://youtu.be/9DGXK6yTWrg
