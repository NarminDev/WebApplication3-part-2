using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Məlumat başlığı mütləq daxil edilməlidir.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "İstifadəçi adı mütləq daxil edilməlidir.")]
        [StringLength(30, ErrorMessage = "İstifadəçi adı 30 simvoldan çox ola bilməz.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "E-poçt ünvanı mütləq daxil edilməlidir.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Parol mütləq daxil edilməlidir.")]
        [StringLength(6, ErrorMessage = "Parol 6 simvoldan çox ola bilməz.")]
        public string Password { get; set; }
    }
}
