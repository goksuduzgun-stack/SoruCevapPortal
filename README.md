# Soru-Cevap Portalı — Vize

Bu sürüm, proje yönergesindeki **Ara Sınav** iş paketleriyle sınırlıdır:

- SQL Server, Code First ve EF Core migration
- Soru, cevap ve kategori modelleri
- Hocanın Product örneğindeki gibi ayrı Repository, Controller ve MVC CRUD sayfaları
- Yönetici paneli: **Start Bootstrap SB Admin 2** şablonu (Bootstrap 4.6) ile, `Areas/Admin` altında
- Cookie tabanlı yönetici oturumu ve yetkilendirme
- Soru/cevap/kategori yönetimi ve AJAX ile soru arama
- Soru ve cevap formları için ayrı ViewModel'ler (`QuestionFormViewModel`, `AnswerFormViewModel`)
- İlk çalıştırmada örnek kategori, soru ve cevaplar otomatik eklenir

Uygulama açıldığında herkese açık **ana sayfa** (soru listesi, kategoriler, arama, soru detayı) gelir. Kullanıcı üyeliği, soru sorma/cevap yazma ekranları, ASP.NET Identity, rol yönetimi ve SignalR final kapsamı olduğu için bu sürümde bulunmaz.

## Adresler

| Adres | Açıklama |
|---|---|
| `/` | Herkese açık ana sayfa |
| `/Home/Detail/{id}` | Soru detayı ve cevapları |
| `/Admin` | Yönetim paneli (giriş yapılmamışsa `/Account/Login` sayfasına yönlendirir) |
| `/Admin/Questions`, `/Admin/Answers`, `/Admin/Categories` | Soru, cevap ve kategori yönetimi |

Ana sayfanın alt kısmındaki **Yönetici Girişi** bağlantısı da yönetim paneline götürür.

## Çalıştırma

Gereksinimler: Visual Studio 2022, .NET 8 SDK ve SQL Server LocalDB.

1. `SoruCevapPortal.slnx` dosyasını açın.
2. Proje klasöründe yönetici hesabını User Secrets ile tanımlayın:

   ```powershell
   dotnet user-secrets set "Admin:Username" "admin" --project .\SoruCevapPortal.csproj
   dotnet user-secrets set "Admin:Password" "kendi-belirledigin-sifre" --project .\SoruCevapPortal.csproj
   ```

   İkinci komuttaki örnek şifreyi kendi belirlediğiniz bir şifreyle değiştirin.
3. Projeyi çalıştırın. İlk açılışta migration'lar uygulanır ve örnek kategoriler eklenir.
4. Sayfanın altındaki **Yönetici Girişi** bağlantısına tıklayın (ya da `/Admin` adresine gidin) ve ayarladığınız yönetici bilgileriyle giriş yapın.
5. Yönetim panelindeki **Sorular** sayfasında `Index`, `Add`, `Update` ve `Delete` işlemlerini deneyin. İşlemler, hocanın Product örneğindeki gibi controller ve ayrı bir repository üzerinden yürütülür; repository veriyi bu sürümde SQL Server/EF Core ile saklar.

Veritabanı bağlantısı `appsettings.json` içindeki `DefaultConnection` ayarındadır. Gerçek parolaları kaynak koduna veya `appsettings.json` dosyasına yazmayın.
