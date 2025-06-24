using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Service.Checkout
{
    public class CheckoutRequest
    {
        [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Số điện thoại không hợp lệ")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Địa chỉ là bắt buộc")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Phương thức thanh toán là bắt buộc")]
        public string PaymentMethod { get; set; }

        public string? OrderId { get; set; } // For payment integration
        public string? VoucherCode { get; set; }
    }
}
