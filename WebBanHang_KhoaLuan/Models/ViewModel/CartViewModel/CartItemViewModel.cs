namespace WebBanHang_KhoaLuan.Models.ViewModel
{
    public class CartItemViewModel
    {
        public List<CartItemModel> CartItems { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal ShippingCost { get; set; }
        public string CouponCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public decimal DiscountAmount { get; set; }// mới luôn
        public VoucherModel AppliedVoucher { get; set; } // Add this property
        
    }
}
