namespace WebBanHang_KhoaLuan.Models.ViewModel.WarrantyViewModel
{
    public class WarrantyDetailViewModel
    {
        public int WarrantyID { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public string UserName { get; set; }
        public DateTime WarrantyStartDate { get; set; }
        public DateTime WarrantyEndDate { get; set; }
        public string WarrantyStatus { get; set; }
        public DateTime? ClaimDate { get; set; }
        public string ClaimDetails { get; set; }
        public string ClaimStatus { get; set; }
        public List<string> ProofImages { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string ClaimedBy { get; set; }
    }
}
