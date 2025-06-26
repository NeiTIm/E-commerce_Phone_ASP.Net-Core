namespace WebBanHang_KhoaLuan.Models.ViewModel.WarrantyViewModel
{
    public class WarrantyDetailViewModel
    {
        public int WarrantyID { get; set; }
        // Thông tin sản phẩm chính
        public int? ProductID { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }

        // Thông tin biến thể (nếu có)
        public int? ProductVariantID { get; set; }
        public string VariantName { get; set; }         // VD: Màu sắc, RAM, Dung lượng
        public string VariantValue { get; set; }        // VD: Đỏ, 8GB, 128GB
        public string VariantImage { get; set; }
        public string UserName { get; set; }
        public DateTime WarrantyStartDate { get; set; }
        public DateTime WarrantyEndDate { get; set; }
        public int WarrantyStatus { get; set; }
        public DateTime? ClaimDate { get; set; }
        public string ClaimDetails { get; set; }
        public string ClaimStatus { get; set; }
        public List<string> ProofImages { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string ClaimedBy { get; set; }
    }
}
