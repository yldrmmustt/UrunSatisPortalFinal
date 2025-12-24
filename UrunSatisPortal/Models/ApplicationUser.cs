using Microsoft.AspNetCore.Identity;

namespace UrunSatisPortal.Models
{
    // Standart IdentityUser'ın üzerine kendi özelliklerimizi ekliyoruz
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; } // "Erkek" veya "Kadın"
        public string? ProfilePicture { get; set; } // Resim yolu
    }
}