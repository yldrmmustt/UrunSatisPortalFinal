using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortal.Models;

namespace UrunSatisPortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProfileController(UserManager<ApplicationUser> userManager, IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }

        // 1. AYARLAR SAYFASINI GETİR
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Auth");

            return View(user);
        }

        // 2. PROFİL BİLGİLERİNİ GÜNCELLE
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(ApplicationUser model, IFormFile? file)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Auth");

            // Bilgileri Güncelle
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;
            user.Gender = model.Gender; // Cinsiyet Güncellemesi

            // Resim Yükleme (Varsa)
            if (file != null)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                string path = Path.Combine(wwwRootPath, @"images\profiles");

                if (!Directory.Exists(path)) Directory.CreateDirectory(path);

                using (var fileStream = new FileStream(Path.Combine(path, fileName), FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }
                user.ProfilePicture = @"/images/profiles/" + fileName;
            }

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
                TempData["success"] = "Profil bilgileriniz güncellendi!";
            else
                TempData["error"] = "Bir hata oluştu.";

            return RedirectToAction("Index");
        }

        // 3. ŞİFRE DEĞİŞTİRME
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword)
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

            if (result.Succeeded)
            {
                TempData["success"] = "Şifreniz başarıyla değiştirildi!";
                // Şifre değişince oturum düşebilir, tekrar giriş yaptırabiliriz ama şimdilik kalsın.
            }
            else
            {
                foreach (var error in result.Errors)
                    TempData["error"] += error.Description + " ";
            }

            return RedirectToAction("Index");
        }
    }
}