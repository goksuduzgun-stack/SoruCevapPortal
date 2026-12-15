using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortal.Data;
using SoruCevapPortal.Hubs;
using SoruCevapPortal.Models;
using SoruCevapPortal.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "SoruCevapPortal.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
});

builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IAnswerRepository, AnswerRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<AppUser>>();

    foreach (var roleName in new[] { "Admin", "User" })
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    var adminUsername = builder.Configuration["Admin:Username"] ?? "admin";
    var adminPassword = builder.Configuration["Admin:Password"] ?? "Admin!2026";
    var adminUser = await userManager.FindByNameAsync(adminUsername);
    if (adminUser == null)
    {
        adminUser = new AppUser
        {
            UserName = adminUsername,
            Email = "admin@sorucevap.local",
            FullName = "Sistem Yöneticisi",
            Bio = "Soru-Cevap Portalı Yöneticisi",
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
    else if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
    {
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }

    var demoUser = await userManager.FindByNameAsync("demo");
    if (demoUser == null)
    {
        demoUser = new AppUser
        {
            UserName = "demo",
            Email = "demo@sorucevap.local",
            FullName = "Ahmet Yılmaz",
            Bio = "Yazılım geliştirme öğrencisi",
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(demoUser, "Demo!2026");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(demoUser, "User");
        }
    }

    if (!context.Categories.Any())
    {
        context.Categories.AddRange(
            new Category { Name = "Genel" },
            new Category { Name = "Yazılım" },
            new Category { Name = "Donanım" },
            new Category { Name = "Veritabanı" });
        await context.SaveChangesAsync();
    }

    if (!context.Questions.Any())
    {
        var genel = context.Categories.FirstOrDefault(c => c.Name == "Genel") ?? context.Categories.First();
        var yazilim = context.Categories.FirstOrDefault(c => c.Name == "Yazılım") ?? genel;
        var donanim = context.Categories.FirstOrDefault(c => c.Name == "Donanım") ?? genel;
        var veritabani = context.Categories.FirstOrDefault(c => c.Name == "Veritabanı") ?? genel;

        context.Questions.AddRange(
            new Question
            {
                Title = "ASP.NET Core MVC'de Repository deseni neden kullanılır?",
                Content = "Controller içinde doğrudan DbContext kullanmak yerine Repository katmanı eklemenin avantajları nelerdir? Büyük projelerde nasıl bir fark yaratır?",
                Category = yazilim,
                UserId = demoUser.Id,
                ViewCount = 42,
                Answers =
                {
                    new Answer
                    {
                        Content = "Veri erişim kodunu tek bir yerde toplar, controller'ları sadeleştirir ve birim test yazmayı kolaylaştırır.",
                        UserId = adminUser.Id,
                        IsAccepted = true
                    },
                    new Answer
                    {
                        Content = "Ayrıca sorgu tekrarlarını önler ve veritabanı mantığını iş mantığından ayırır.",
                        UserId = demoUser.Id
                    }
                }
            },
            new Question
            {
                Title = "SQL Server'da Code-First Migration nasıl çalışır?",
                Content = "Model sınıflarımda değişiklik yaptığımda veritabanı şemasını veri kaybetmeden nasıl güncelleyebilirim?",
                Category = veritabani,
                UserId = demoUser.Id,
                ViewCount = 27,
                Answers =
                {
                    new Answer
                    {
                        Content = "Package Manager Console veya CLI üzerinden 'dotnet ef migrations add MigrationAdi' ve ardından 'dotnet ef database update' komutlarını çalıştırmanız yeterlidir.",
                        UserId = adminUser.Id,
                        IsAccepted = true
                    }
                }
            },
            new Question
            {
                Title = "Laptop için 8 GB RAM yeterli mi?",
                Content = "Visual Studio ve SQL Server ile çalışırken 8 GB RAM yeterli olur mu, yoksa 16 GB'a mı yükseltmeliyim?",
                Category = donanim,
                UserId = demoUser.Id,
                ViewCount = 19,
                Answers =
                {
                    new Answer
                    {
                        Content = "Çalışır ama aynı anda tarayıcı ve SQL Server açıkken yavaşlayabilir. Geliştirme için 16 GB RAM öneririm.",
                        UserId = adminUser.Id
                    }
                }
            },
            new Question
            {
                Title = "İyi bir soru nasıl sorulur?",
                Content = "Sorularıma daha hızlı ve doğru cevap almak için nelere dikkat etmeliyim?",
                Category = genel,
                UserId = adminUser.Id,
                ViewCount = 15
            });
        await context.SaveChangesAsync();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapHub<AdminNotificationHub>("/hubs/admin");

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
