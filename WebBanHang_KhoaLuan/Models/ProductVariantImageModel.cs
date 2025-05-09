using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class ProductVariantImageModel
    {
        [Key]
        public int ImageID { get; set; }

        [ForeignKey("Variant")]
        public int VariantID { get; set; }

        [Required]
        [StringLength(255)]
        public string ImageURL { get; set; }
        public string? AltText { get; set; }  // Mô tả ảnh (optional)
        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public DateTime? UpdatedDate { get; set; }
        public ProductVariantModel Variant { get; set; }
    }
}
