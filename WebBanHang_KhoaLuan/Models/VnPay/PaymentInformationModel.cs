namespace WebBanHang_KhoaLuan.Models.VnPay
{
    public class PaymentInformationModel
    {
        public string OrderType { get; set; }
        public double Amount { get; set; }
        public string OrderDescription { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }  
        public string FullAddress { get; set; }  
    }

}
