using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class ProductImageModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public string ImageUrl { get; set; }  // URL ảnh sản phẩm

        public string? AltText { get; set; }  // Mô tả ảnh (optional)
        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public DateTime? UpdatedDate { get; set; }
        [ForeignKey("ProductId")]
        public ProductModel Product { get; set; }
    }
}
