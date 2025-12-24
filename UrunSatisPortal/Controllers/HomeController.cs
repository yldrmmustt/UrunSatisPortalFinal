using Microsoft.AspNetCore.Mvc;
using UrunSatisPortal.Models;
using UrunSatisPortal.Repositories;
using System.Linq; // LINQ sorgularý için þart

namespace UrunSatisPortal.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Category> _categoryRepository; // ?? Kategoriler için yeni repo

        // Constructor'a CategoryRepository'i de ekledik
        public HomeController(IRepository<Product> productRepository, IRepository<Category> categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        // ?? Index Artýk Parametre Alabiliyor (Arama ve Filtreleme için)
        public IActionResult Index(string search, int? categoryId)
        {
            // 1. Önce tüm ürünleri çek (Henüz veritabanýndan gelmedi, sorgu hazýrlanýyor)
            var productsQuery = _productRepository.GetAll().AsQueryable();

            // 2. Arama yapýldýysa filtrele
            if (!string.IsNullOrEmpty(search))
            {
                // Büyük/küçük harf duyarlýlýðýný kaldýrmak için ToLower() kullanabilirsin ama SQL zaten halleder.
                productsQuery = productsQuery.Where(p => p.Name.Contains(search) || p.Description.Contains(search));
                ViewBag.SearchTerm = search; // Arama kutusunda yazý kalsýn diye
            }

            // 3. Kategori seçildiyse filtrele
            if (categoryId != null && categoryId > 0)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId);
                ViewBag.SelectedCategory = categoryId;
            }

            // 4. Yan menü için kategorileri gönder
            ViewBag.Categories = _categoryRepository.GetAll();

            // 5. Filtrelenmiþ listeyi View'e gönder
            return View(productsQuery.ToList());
        }
    }
}