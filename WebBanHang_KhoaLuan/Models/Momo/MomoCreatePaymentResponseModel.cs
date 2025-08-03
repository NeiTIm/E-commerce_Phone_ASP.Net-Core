namespace WebBanHang_KhoaLuan.Models.Momo
{
    public class MomoCreatePaymentResponseModel
    {
        public string partnerCode { get; set; }
        public string requestId { get; set; }
        public string orderId { get; set; }
        public long amount { get; set; }
        public long responseTime { get; set; }
        public string message { get; set; }
        public int resultCode { get; set; } // Đổi từ ErrorCode sang resultCode
        public string payUrl { get; set; } // Viết thường để match JSON response
        public string qrCodeUrl { get; set; }
        public string deeplink { get; set; }
        public string deeplinkWebInApp { get; set; }
        public string signature { get; set; }
    }
}