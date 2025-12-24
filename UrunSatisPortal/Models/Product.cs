using Microsoft.AspNetCore.Mvc.ModelBinding.Validation; // ValidateNever için gerekli
using System.ComponentModel.DataAnnotations; // Zorunlu alanlar için gerekli
using System.ComponentModel.DataAnnotations.Schema;
using UrunSatisPortal.Models;

namespace UrunSatisPortal.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı boş geçilemez.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Açıklama boş geçilemez.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Fiyat boş geçilemez.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Stok adedi boş geçilemez.")]
        [Range(0, 10000, ErrorMessage = "Stok 0 ile 10000 arasında olmalıdır.")]
        public int Stock { get; set; }

        // 👇 YENİ EKLENEN: Resim Yolu (Boş olabilir)
        [ValidateNever]
        public string? ImageUrl { get; set; }

        // Yabancı Anahtar (Foreign Key)
        [Required(ErrorMessage = "Lütfen bir kategori seçin.")]
        public int CategoryId { get; set; }

        // Navigation Property (İlişki Nesnesi)
        [ForeignKey("CategoryId")]
        [ValidateNever] // Form gönderirken doğrulama hatası vermemesi için şart
        public virtual Category? Category { get; set; }
    }
}