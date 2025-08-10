namespace WebBanHang_KhoaLuan.Models
{
    public class CommitmentModel
    {
        public Guid Id { get; set; }
        public Guid StoreInfoId { get; set; }
        public string Icon { get; set; } // ví dụ: "fas fa-check-circle"
        public string Title { get; set; }
        public string Detail { get; set; }
        public int DisplayOrder { get; set; }

        // Navigation
        public StoreInfoModel StoreInfo { get; set; }
    }
}
