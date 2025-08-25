using System;
using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class SpecialOfferModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Tiêu đề ưu đãi")]
        public string Title { get; set; }

        [Required]
        [Range(0, 100)]
        [Display(Name = "Phần trăm giảm giá chính")]
        public int DiscountPercent { get; set; }

        [Required]
        [Range(0, 100)]
        [Display(Name = "Giảm thêm")]
        public int ExtraDiscount { get; set; } 

        [Required]
        [StringLength(50)]
        [Display(Name = "Mã voucher")]
        public string VoucherCode { get; set; } 

        [Required]
        [Display(Name = "Thời gian hiệu lực")]
        public TimeSpan Duration { get; set; }

        [Display(Name = "Đang hoạt động")]
        public bool IsActive { get; set; } 
    }
}
