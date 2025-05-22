using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanHang_KhoaLuan.Models
{
    public class OrderDetailModel
    {
        // Mã chi tiết đơn hàng
        [Key]
        public int OrderDetailId { get; set; }

        // Mã đơn hàng mà chi tiết này thuộc về
        public string OrderCode { get; set; }

        [ForeignKey("Product")]
        public int? ProductId { get; set; }

        [ForeignKey("ProductVariant")]
        public int? ProductVariantId { get; set; }

        // Số lượng của sản phẩm trong chi tiết đơn hàng
        public int Quantity { get; set; }

        // Giá của sản phẩm trong đơn hàng (Có thể là giá của biến thể)
        public decimal Price { get; set; }

        // Giảm giá cho sản phẩm trong chi tiết đơn hàng
        public decimal? Discount { get; set; }

        // Tên sản phẩm (Lặp lại thông tin từ ProductModel)
        public string? ProductName { get; set; }

        // Mô tả về biến thể sản phẩm (Lấy từ ProductVariantModel)
        public string? VariantDescription { get; set; }

        // Ảnh của sản phẩm (Lấy từ ProductVariantModel)
        public string? ProductImage { get; set; }
        // Ảnh của biến thể sản phẩm (Lấy từ ProductVariantModel)
        public string? ProductVariantImage { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        // Liên kết đến sản phẩm trong đơn hàng
        public ProductModel Product { get; set; }

        // Liên kết đến biến thể sản phẩm trong đơn hàng
        public ProductVariantModel ProductVariant { get; set; }
    }
}
