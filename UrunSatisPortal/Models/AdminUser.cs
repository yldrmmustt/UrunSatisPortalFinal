using System.ComponentModel.DataAnnotations;

namespace UrunSatisPortal.Models
{
    public class AdminUser
    {
        public int Id { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
