using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class DiscountModel
    {
        [Key]
        public int DiscountID { get; set; } // ID của chương trình giảm giá
        [Required]
        [ForeignKey("Product")]
        public int ProductID { get; set; }

        [ForeignKey("ProductVariant")]
        public int? ProductVariantID { get; set; } // Tùy chọn: Nếu giảm giá áp dụng cho biến thể

        [Required(ErrorMessage = "Yêu cầu nhập giá giảm")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountPrice { get; set; }
        [Required(ErrorMessage = "Yêu cầu nhập ngày bắt đầu")]
        public DateTime? DiscountStartDate { get; set; } // Ngày bắt đầu giảm giá
        [Required(ErrorMessage = "Yêu cầu nhập ngày kết thúc")]
        public DateTime? DiscountEndDate { get; set; } // Ngày kết thúc giảm giá
         [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now; // Ngày tạo chương trình giảm giá

        public DateTime? UpdatedDate { get; set; } // Ngày cập nhật chương trình giảm giá

        public virtual ProductModel Product { get; set; } // Liên kết với sản phẩm

        public virtual ProductVariantModel? ProductVariant { get; set; } // Liên kết với biến thể (nếu có)
    }
}
