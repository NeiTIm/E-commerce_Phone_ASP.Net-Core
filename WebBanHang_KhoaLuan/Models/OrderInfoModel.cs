using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class OrderInfoModel
    {
        public string FullName { get; set; }
        public string OrderId { get; set; }
        public string OrderInfomation { get; set; }
        public string FullAddress { get; set; }
        public string PhoneNumber { get; set; }
        [Range(10000, double.MaxValue, ErrorMessage = "Số tiền tối thiểu là 10,000 VND")]
        public double Amount { get; set; } // Đổi từ string sang double
    }
}