using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class ProductSpecialFeaturesModel
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Product")]
        public int ProductID { get; set; }
        public ProductModel Product { get; set; }

        [Required]
        [StringLength(100)]
        public string? FeatureName { get; set; }

        [StringLength(255)]
        public string? Description { get; set; }
    }

}
