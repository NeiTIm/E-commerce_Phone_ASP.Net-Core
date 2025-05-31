using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models.ViewModel.WarrantyViewModel
{
    public class WarrantyRequestViewModel
    {
        [Required]
        public int OrderDetailId { get; set; }

        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; }

        [Display(Name = "Hình ảnh sản phẩm")]
        public string ProductImage { get; set; }

        [Required(ErrorMessage = "Vui lòng mô tả vấn đề")]
        [Display(Name = "Mô tả vấn đề")]
        [StringLength(1000, ErrorMessage = "Mô tả không vượt quá 1000 ký tự")]
        public string ProblemDescription { get; set; }

        [Display(Name = "Hình ảnh minh chứng (nếu có)")]
        public IFormFile[] ProofImages { get; set; }
    }
}
