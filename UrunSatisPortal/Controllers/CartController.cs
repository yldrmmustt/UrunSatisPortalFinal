using Microsoft.AspNetCore.Mvc;
using UrunSatisPortal.Models;
using UrunSatisPortal.Repositories;
using UrunSatisPortal.Extensions; // Az önce yazdığımız helper

namespace UrunSatisPortal.Controllers
{
    public class CartController : Controller
    {
        private readonly IRepository<Product> _productRepository;

        public CartController(IRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        // 1. SEPETE EKLE (AJAX İLE ÇALIŞIR)
        [HttpPost]
        public IActionResult AddToCart(int id)
        {
            Product product = _productRepository.GetById(id);
            if (product == null) return Json(new { success = false, message = "Ürün bulunamadı!" });

            // Mevcut sepeti Session'dan çek (Yoksa boş liste oluştur)
            List<CartItem> cart = HttpContext.Session.GetObject<List<CartItem>>("Sepet") ?? new List<CartItem>();

            // Ürün zaten sepette var mı?
            CartItem existingItem = cart.FirstOrDefault(x => x.Product.Id == id);

            if (existingItem != null)
            {
                existingItem.Quantity++; // Varsa adedini artır
            }
            else
            {
                cart.Add(new CartItem { Product = product, Quantity = 1 }); // Yoksa yeni ekle
            }

            // Sepeti tekrar Session'a kaydet
            HttpContext.Session.SetObject("Sepet", cart);

            // Geriye toplam sepet adedini dön (Sepet ikonunu güncellemek için)
            return Json(new { success = true, message = "Ürün sepete eklendi!", cartCount = cart.Sum(x => x.Quantity) });
        }

        // 2. SEPETİM SAYFASI
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>("Sepet") ?? new List<CartItem>();
            return View(cart);
        }

        // 3. SEPETTEN SİL
        public IActionResult Remove(int id)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>("Sepet");

            if (cart != null)
            {
                var itemToRemove = cart.FirstOrDefault(x => x.Product.Id == id);
                if (itemToRemove != null)
                {
                    cart.Remove(itemToRemove);
                    HttpContext.Session.SetObject("Sepet", cart);
                }
            }
            return RedirectToAction("Index");
        }
    }
}