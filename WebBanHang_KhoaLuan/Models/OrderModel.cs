using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanHang_KhoaLuan.Models
{
    namespace WebBanHang_KhoaLuan.Models
    {
        public class OrderModel
        {
            // Mã đơn hàng
            [Key]
            public int OrderId { get; set; }

            // Mã đơn hàng
            public string OrderCode { get; set; }

            // Phí vận chuyển
            public decimal? ShippingCost { get; set; }

            // Phương thức thanh toán
            public string? PaymentMethod { get; set; }

            [ForeignKey("Voucher")]
            public string? VoucherCode { get; set; }  // Liên kết với Voucher nếu có

            // Tên người mua
            public string UserName { get; set; }

            // Email của người mua
            public string UserEmail { get; set; }

            // Số điện thoại của người mua
            public string PhoneNumber { get; set; }

            // Địa chỉ giao hàng
            public string Address { get; set; }

            // Ngày tạo đơn hàng
            public DateTime CreatedDate { get; set; }

            // Trạng thái đơn hàng
            public int Status { get; set; }

            // Mô tả trạng thái đơn hàng
            public string? StatusDescription { get; set; }

            // Ngày giao hàng dự kiến
            public DateTime? EstimatedDeliveryDate { get; set; }

            // Tổng số tiền của đơn hàng bao gồm phí vận chuyển và giảm giá
            public decimal TotalAmount { get; set; }

            // Trạng thái thanh toán của đơn hàng
            public string? PaymentStatus { get; set; }

            // Ngày thanh toán
            public DateTime? PaymentDate { get; set; }

            // Tổng số tiền giảm giá
            public decimal? DiscountAmount { get; set; }

            //
            public string? UserID { get; set; }
            [ForeignKey("UserID")]
            public virtual AppUserModel? User { get; set; } // Tham chiếu đến người dùng trong bảng AppUserModel
        }
    }



}
