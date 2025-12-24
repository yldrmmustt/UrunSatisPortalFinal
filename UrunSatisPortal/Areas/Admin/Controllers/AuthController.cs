using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortal.Models;

namespace UrunSatisPortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AuthController : Controller
    {
        // ARTIK IdentityUser DEĞİL, ApplicationUser KULLANIYORUZ 👇
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AuthController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        // 1. GİRİŞ SAYFASI (GET)
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // 2. GİRİŞ YAPMA İŞLEMİ (POST)
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (!ModelState.IsValid) return View();

            // 1. Giriş Yapmayı Dene
            var result = await _signInManager.PasswordSignInAsync(email, password, isPersistent: true, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                // 2. Kullanıcıyı Bul ve Rolünü Kontrol Et
                var user = await _userManager.FindByEmailAsync(email);

                // Eğer kullanıcı gerçekten Admin ise:
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    // 👇 KESİN ÇÖZÜM: Açıkça "Admin alanındaki Dashboard'a git" diyoruz.
                    return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                }
                else
                {
                    // Giriş yaptı ama Admin değilse (Müşteriyse) -> Çıkış yaptır ve uyar
                    await _signInManager.SignOutAsync();
                    ViewBag.Error = "Giriş başarılı ama YÖNETİCİ yetkiniz yok!";
                    return View();
                }
            }

            ViewBag.Error = "E-posta veya şifre hatalı!";
            return View();
        }

        // 3. ÇIKIŞ YAPMA (LOGOUT)
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        // ==========================================
        // 🔴 ADMIN KAYIT SAYFASI (GET)
        // ==========================================
        [HttpGet]
        public IActionResult Register()
        {
            // Eğer zaten giriş yapmışsa Dashboard'a at
            if (_signInManager.IsSignedIn(User)) return RedirectToAction("Index", "Dashboard");
            return View();
        }

        // ==========================================
        // 🔴 ADMIN KAYIT İŞLEMİ (POST)
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> Register(ApplicationUser model, string password, string adminCode)
        {
            // 1. GÜVENLİK KONTROLÜ: Admin kodu doğru mu?
            // Bu kodu sen belirliyorsun (Örn: "SAU2025"). Bunu bilmeyen admin olamaz.
            if (adminCode != "ADMN2025")
            {
                ViewBag.Error = "Hatalı Admin Davet Kodu! Yetkisiz işlem.";
                return View(model);
            }

            // 2. Kullanıcı Nesnesini Oluştur
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Gender = "Belirtilmedi", // İstersen formdan alabilirsin
                ProfilePicture = ""
            };

            // 3. Kullanıcıyı Kaydet
            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                // ⭐ KRİTİK NOKTA: Buradan kayıt olan herkes "ADMIN" olur
                await _userManager.AddToRoleAsync(user, "Admin");

                TempData["success"] = "Admin hesabı oluşturuldu! Giriş yapabilirsiniz.";

                // Kayıt bitince Admin Giriş Sayfasına yönlendir
                return RedirectToAction("Login", "Auth");
            }

            // Hata varsa göster (Örn: Şifre çok kısa)
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }
     }
    }
