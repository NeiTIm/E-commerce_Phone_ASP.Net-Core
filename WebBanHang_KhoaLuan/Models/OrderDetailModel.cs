using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanHang_KhoaLuan.Models
{
    public class OrderDetailModel
    {
        [Key]
        public int OrderDetailId { get; set; }

        [Required]
        public string OrderCode { get; set; }

        [ForeignKey("Product")]
        public int? ProductId { get; set; }

        [ForeignKey("ProductVariant")]
        public int? ProductVariantId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Discount { get; set; }

        // Removed redundant fields: ProductName, ProductImage, ProductVariantImage, VariantDescription
        // These can be accessed via Product and ProductVariant navigation properties

       
        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public AppUserModel? User { get; set; }

        public ProductModel Product { get; set; }
        public ProductVariantModel ProductVariant { get; set; }
        public RatingModel? Rating { get; set; }
        public CommentModel? Comment { get; set; }
        public WarrantyModel? Warranty { get; set; }

        // Mối quan hệ với VoucherModel (Voucher có thể áp dụng cho sản phẩm này)
        [ForeignKey("VoucherId")]
        public int? VoucherId { get; set; }

        public VoucherModel? Voucher { get; set; }  // Voucher áp dụng cho sản phẩm trong chi tiết đơn hàng

    }
}