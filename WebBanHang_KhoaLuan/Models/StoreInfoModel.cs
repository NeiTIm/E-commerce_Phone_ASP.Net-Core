namespace WebBanHang_KhoaLuan.Models
{
    public class StoreInfoModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        // Navigation
        public ICollection<CommitmentModel> Commitments { get; set; }
    }
}
