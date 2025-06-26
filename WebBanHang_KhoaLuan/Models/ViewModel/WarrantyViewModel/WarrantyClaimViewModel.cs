using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models.ViewModel.WarrantyViewModel
{
    public class WarrantyClaimViewModel
    {
        public int WarrantyID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mô tả lỗi.")]
        public string ClaimDetails { get; set; }

        public List<IFormFile> ProofFiles { get; set; }
    }
}
