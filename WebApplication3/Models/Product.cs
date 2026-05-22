using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Məhsulun başlığı mütləq daxil edilməlidir.")]
        [StringLength(100, ErrorMessage = "Başlıq 100 simvoldan çox ola bilməz.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Məhsulun təsviri mütləq daxil edilməlidir.")]
        [StringLength(500, ErrorMessage = "Təsvir 500 simvoldan çox ola bilməz.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Qiymət mütləq daxil edilməlidir.")]
        [Range(0.01, 10000.00, ErrorMessage = "Qiymət 0.01 ilə 10,000 arasında olmalıdır.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // Şəkil faylının adını bazada saxlamaq üçün
        public string? ImageUrl { get; set; }

        [Range(1, 5, ErrorMessage = "Ulduz sayı 1 ilə 5 arasında olmalıdır.")]
        public int Rating { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Rəy sayı mənfi ola bilməz.")]
        public int ReviewCount { get; set; }

        public int CategoryId { get; set; }

        public Category? Category { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}


