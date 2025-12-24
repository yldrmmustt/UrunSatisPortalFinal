using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortal.Models;

namespace UrunSatisPortal.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ============================
        // 🟢 GİRİŞ YAP (LOGIN)
        // ============================
        [HttpGet]
        public IActionResult Login()
        {
            if (_signInManager.IsSignedIn(User)) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            // ... kontroller ...
            var result = await _signInManager.PasswordSignInAsync(email, password, isPersistent: true, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                // Kullanıcıyı bul
                var user = await _userManager.FindByEmailAsync(email);

                // Rolünü kontrol et
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    return RedirectToAction("Index", "Dashboard", new { area = "Admin" }); // Adminse Panele
                }

                return RedirectToAction("Index", "Home"); // Müşteriyse Siteye
            }

            // Hatalı girişte tekrar login sayfasını göster
            ModelState.AddModelError("", "Invalid login attempt.");
            return View();
        }

        // ============================
        // 🔵 KAYIT OL (REGISTER)
        // ============================
        [HttpGet]
        public IActionResult Register()
        {
            
            if (_signInManager.IsSignedIn(User)) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(ApplicationUser model, string password)
        {
            // Yeni kullanıcı nesnesi oluşturuyoruz
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Gender = "Belirtilmedi", // İstersen formdan da alabilirsin
                ProfilePicture = "" // Varsayılan boş
            };

            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                // Kayıt olur olmaz giriş de yaptırıyoruz
                await _userManager.AddToRoleAsync(user, "Customer");
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        // ============================
        // 🔴 ÇIKIŞ YAP (LOGOUT)
        // ============================
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}