namespace WebBanHang_KhoaLuan.Models.ViewModel.WarrantyViewModel
{
    public class WarrantyViewModel
    {
        public int WarrantyID { get; set; }
        public string ProductName { get; set; }
        public int OrderID { get; set; }
        public DateTime WarrantyStartDate { get; set; }
        public DateTime WarrantyEndDate { get; set; }
        public string WarrantyStatus { get; set; }
        public string ClaimStatus { get; set; }
        public DateTime? ClaimDate { get; set; }
        public string ProofImages { get; set; }
    }
}
