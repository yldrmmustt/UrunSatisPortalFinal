using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortal.Models;
using UrunSatisPortal.Repositories;

namespace UrunSatisPortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IRepository<Product> _productRepo;
        private readonly IRepository<Category> _categoryRepo;
        // Eğer kullanıcı sayısı lazımsa UserManager da eklenebilir ama şimdilik ürünlere odaklanalım.

        public DashboardController(IRepository<Product> productRepo, IRepository<Category> categoryRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
        }

        public IActionResult Index()
        {
            // İstatistikleri hesapla
            ViewBag.ProductCount = _productRepo.GetAll().Count();
            ViewBag.CategoryCount = _categoryRepo.GetAll().Count();

            // Stoktaki toplam ürün sayısı (Örn: 5 iPhone + 3 Samsung = 8 ürün)
            ViewBag.TotalStock = _productRepo.GetAll().Sum(x => x.Stock);

            // Stok durumu kritik olan ürünler (5 taneden az kalanlar)
            ViewBag.CriticalStock = _productRepo.GetAll().Count(x => x.Stock < 5 && x.Stock > 0);

            return View();
        }
    }
}