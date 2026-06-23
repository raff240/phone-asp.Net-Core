using System.ComponentModel.DataAnnotations;

namespace phone.Models{
    public class Product
    {
        [Key] // لتحديد أن هذا الحقل هو المفتاح الأساسي
        public int Id { get; set; }

        [Required(ErrorMessage = "يرجى إدخال اسم المنتج")]
        [StringLength(100)]
        public string Name { get; set; }

        [Range(0.01, 100000, ErrorMessage = "يجب أن يكون السعر أكبر من صفر")]
        public decimal Price { get; set; }

        // جعلنا النص يقبل قيمة فارغة (nullable) في حال لم تكن الصورة إجبارية
        public string? Image { get; set; } 
    }
}