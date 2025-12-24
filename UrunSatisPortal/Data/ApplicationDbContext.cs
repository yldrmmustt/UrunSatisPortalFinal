using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // 👇 Bu kütüphane şart
using Microsoft.EntityFrameworkCore;
using UrunSatisPortal.Models;

namespace UrunSatisPortal.Data
{
    // DİKKAT: Artık 'DbContext' değil 'IdentityDbContext' kullanıyoruz.
    // Bu, Identity tablolarını (AspNetUsers vb.) otomatik getirir.
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        // NOT: Identity kullandığımız için artık bu eski 'AdminUsers' tablosuna ihtiyacımız kalmayacak.
        // Ama şimdilik hata vermesin diye durabilir. İlerde sileceğiz.
        public DbSet<AdminUser> AdminUsers { get; set; }
    }
}