using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortal.Data;
using SoruCevapPortal.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
{
    options.Cookie.Name = "SoruCevapPortal.Admin";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
});
builder.Services.AddControllersWithViews();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<QuestionRepository>();
builder.Services.AddScoped<AnswerRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();

    if (!context.Categories.Any())
    {
        context.Categories.AddRange(
            new SoruCevapPortal.Models.Category { Name = "Genel" },
            new SoruCevapPortal.Models.Category { Name = "Yazılım" },
            new SoruCevapPortal.Models.Category { Name = "Donanım" });
        await context.SaveChangesAsync();
    }
}

// Örnek sorular ve cevaplar (yalnızca veritabanında hiç soru yoksa eklenir)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (!context.Questions.Any())
    {
        var genel = context.Categories.FirstOrDefault(c => c.Name == "Genel") ?? context.Categories.First();
        var yazilim = context.Categories.FirstOrDefault(c => c.Name == "Yazılım") ?? genel;
        var donanim = context.Categories.FirstOrDefault(c => c.Name == "Donanım") ?? genel;

        context.Questions.AddRange(
            new SoruCevapPortal.Models.Question
            {
                Title = "ASP.NET Core MVC'de Repository deseni neden kullanılır?",
                Content = "Controller içinde doğrudan DbContext kullanmak yerine Repository katmanı eklemenin avantajları nelerdir?",
                Category = yazilim,
                Answers =
                {
                    new SoruCevapPortal.Models.Answer { Content = "Veri erişim kodunu tek bir yerde toplar, controller'ları sadeleştirir ve test etmeyi kolaylaştırır." },
                    new SoruCevapPortal.Models.Answer { Content = "Veritabanı teknolojisi değişirse sadece repository sınıflarını değiştirmeniz yeterli olur." }
                }
            },
            new SoruCevapPortal.Models.Question
            {
                Title = "Laptop için 8 GB RAM yeterli mi?",
                Content = "Visual Studio ve SQL Server ile çalışırken 8 GB RAM yeterli olur mu, yoksa 16 GB'a mı yükseltmeliyim?",
                Category = donanim,
                Answers =
                {
                    new SoruCevapPortal.Models.Answer { Content = "Çalışır ama yavaşlayabilir. Yazılım geliştirme için 16 GB RAM öneririm." }
                }
            },
            new SoruCevapPortal.Models.Question
            {
                Title = "İyi bir soru nasıl sorulur?",
                Content = "Sorularıma daha hızlı ve doğru cevap almak için nelere dikkat etmeliyim?",
                Category = genel,
                Answers =
                {
                    new SoruCevapPortal.Models.Answer { Content = "Açık bir başlık yazın, problemi ve denediklerinizi kısaca anlatın, doğru kategoriyi seçin." }
                }
            });
        await context.SaveChangesAsync();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Yönetici paneli: /Admin adresinden açılır (Areas/Admin)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// Herkese açık site: uygulama ilk açıldığında Home/Index (ana sayfa) gelir
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
