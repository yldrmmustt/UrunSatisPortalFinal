using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortal.Data;
using UrunSatisPortal.Hubs;
using UrunSatisPortal.Models;
using UrunSatisPortal.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// ??? SERVÝS EKLEME BÖLÜMÜ (BUILD'DEN ÖNCE)
// ==========================================

// 1. Veritabaný Baðlantýsý
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Identity (Üyelik ve Rol Sistemi)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// 3. Cookie (Çerez) ve Yönlendirme Ayarlarý
// (Hepsini tek blokta topladým, çakýþma olmasýn)
builder.Services.ConfigureApplicationCookie(options =>
{
    // Giriþ yapmamýþ kullanýcýyý Admin giriþine at
    options.LoginPath = "/Admin/Auth/Login";

    // Çýkýþ yapýnca Admin çýkýþýna git
    options.LogoutPath = "/Admin/Auth/Logout";

    // Yetkisi yetmeyeni (404 vermemesi için) yine giriþe at
    options.AccessDeniedPath = "/Admin/Auth/Login";

    options.ExpireTimeSpan = TimeSpan.FromMinutes(60); // Süreyi 1 saat yaptým rahat et
    options.SlidingExpiration = true;
});

// 4. Repository Servisi
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// 5. MVC Servisi
builder.Services.AddControllersWithViews();

// 6. Session (Sepet için)
builder.Services.AddSession();

// 7. SignalR (Bildirimler için)
builder.Services.AddSignalR();

// ==========================================
// ?? FIRINA VERME ANI
// ==========================================
var app = builder.Build();

// ==========================================
// ?? UYGULAMA AYARLARI (BUILD'DEN SONRA)
// ==========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // Session, Auth'dan önce olmalý

app.UseAuthentication(); // Kimlik Kontrolü
app.UseAuthorization();  // Yetki Kontrolü

// ?? ROTALAR (Önce Admin, Sonra Standart)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ?? SIGNALR ROTASI
app.MapHub<GeneralHub>("/general-hub");

// ===========================================
// ?? OTOMATÝK ROL VE ADMÝN OLUÞTURMA KODU
// ===========================================
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    // 1. Roller yoksa oluþtur
    if (!await roleManager.RoleExistsAsync("Admin")) await roleManager.CreateAsync(new IdentityRole("Admin"));
    if (!await roleManager.RoleExistsAsync("Customer")) await roleManager.CreateAsync(new IdentityRole("Customer"));

    // ?? SENÝN E-POSTAN
    string myEmail = "yldrmhg02@gmail.com";

    var user = await userManager.FindByEmailAsync(myEmail);

    // A) Eðer kullanýcý yoksa oluþtur
    if (user == null)
    {
        user = new ApplicationUser
        {
            UserName = myEmail,
            Email = myEmail,
            FirstName = "Patron",
            LastName = "Kiþi",
            Gender = "Erkek",
            EmailConfirmed = true
        };
        // Þifreni kodda belirlediðin gibi ayarladým
        await userManager.CreateAsync(user, "Mustafa02");
    }

    // B) Kullanýcýya ADMÝN Yetkisi Ver
    // (Önceki kodda burada hata vardý, noktalý virgülü kaldýrdým ve parantez ekledim)
    if (!await userManager.IsInRoleAsync(user, "Admin"))
    {
        await userManager.AddToRoleAsync(user, "Admin");
    }
}
// ===========================================

app.Run();