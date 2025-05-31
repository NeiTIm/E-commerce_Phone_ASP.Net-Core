namespace WebBanHang_KhoaLuan.Models.ViewModel.WarrantyViewModel
{
    public class PurchaseViewModel
    {
        public int OrderDetailId { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public DateTime PurchaseDate { get; set; }
        public int? WarrantyStatus { get; set; }
        public DateTime? WarrantyEndDate { get; set; }
    }
}
