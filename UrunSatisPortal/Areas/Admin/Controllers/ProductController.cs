using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UrunSatisPortal.Models;
using UrunSatisPortal.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.SignalR;
using UrunSatisPortal.Hubs;

namespace UrunSatisPortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Category> _categoryRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHubContext<GeneralHub> _hubContext;

        public ProductController(IRepository<Product> productRepository,
                                 IRepository<Category> categoryRepository,
                                 IWebHostEnvironment webHostEnvironment,
                                 IHubContext<GeneralHub> hubContext)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _webHostEnvironment = webHostEnvironment;
            _hubContext = hubContext;
        }

        public IActionResult Index()
        {
            // 👇 Artık "includeProperties" parametresini kullanabiliriz!
            var products = _productRepository.GetAll(includeProperties: "Category");
            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.CategoryList = new SelectList(_categoryRepository.GetAll(), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;

                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    string productPath = Path.Combine(wwwRootPath, @"images\product");

                    if (!Directory.Exists(productPath)) Directory.CreateDirectory(productPath);

                    using (FileStream fileStream = new(Path.Combine(productPath, fileName), FileMode.Create))
                    {
                        await file.CopyToAsync(fileStream);
                    }

                    product.ImageUrl = @"/images/product/" + fileName;
                }

                _productRepository.Add(product);
                _productRepository.Save();

                // SignalR Bildirimi
                await _hubContext.Clients.All.SendAsync("ReceiveMessage", "Yeni ürün eklendi: " + product.Name);

                return RedirectToAction("Index");
            }

            ViewBag.CategoryList = new SelectList(_categoryRepository.GetAll(), "Id", "Name");
            return View(product);
        }

        // ==========================================
        // 👇 GÜNCELLENEN EDIT (GET) METODU
        // ==========================================
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0) return NotFound();

            var product = _productRepository.GetById(id.Value);
            if (product == null) return NotFound();

            // Kategorileri Dropdown için hazırla
            ViewBag.CategoryList = new SelectList(_categoryRepository.GetAll(), "Id", "Name");

            return View(product);
        }

        // ==========================================
        // 👇 GÜNCELLENEN VE GÜVENLİ EDIT (POST) METODU
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product model, IFormFile? file)
        {
            // 1. Önce veritabanındaki orijinal kaydı çek (Hata almamak için)
            var existingProduct = _productRepository.GetById(model.Id);

            if (existingProduct == null) return NotFound();

            // 2. Temel bilgileri güncelle
            existingProduct.Name = model.Name;
            existingProduct.Description = model.Description;
            existingProduct.Price = model.Price;
            existingProduct.Stock = model.Stock;
            existingProduct.CategoryId = model.CategoryId;

            // 3. Resim İşlemleri
            if (file != null)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                string productPath = Path.Combine(wwwRootPath, @"images\product");

                if (!Directory.Exists(productPath)) Directory.CreateDirectory(productPath);

                // A) Eski resim varsa fiziksel olarak sil
                if (!string.IsNullOrEmpty(existingProduct.ImageUrl))
                {
                    var oldImagePath = Path.Combine(wwwRootPath, existingProduct.ImageUrl.TrimStart('/').Replace("/", "\\"));
                    if (System.IO.File.Exists(oldImagePath)) System.IO.File.Delete(oldImagePath);
                }

                // B) Yeni resmi kaydet
                using (var fileStream = new FileStream(Path.Combine(productPath, fileName), FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                // C) Veritabanı yolunu güncelle
                existingProduct.ImageUrl = @"/images/product/" + fileName;
            }
            // Not: file null ise existingProduct.ImageUrl'e dokunmuyoruz, eski resim kalıyor.

            // 4. Kaydet
            _productRepository.Update(existingProduct);
            _productRepository.Save();

            TempData["success"] = "Ürün başarıyla güncellendi!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteAjax(int id)
        {
            var product = _productRepository.GetById(id);
            if (product != null)
            {
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, product.ImageUrl.TrimStart('/').Replace("/", "\\"));
                    if (System.IO.File.Exists(oldImagePath)) System.IO.File.Delete(oldImagePath);
                }

                _productRepository.Delete(id);
                _productRepository.Save();
                return Json(new { success = true, message = "Ürün başarıyla silindi!" });
            }
            return Json(new { success = false, message = "Ürün bulunamadı!" });
        }
    }
}