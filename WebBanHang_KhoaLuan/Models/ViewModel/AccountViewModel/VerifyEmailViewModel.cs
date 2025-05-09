using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models.ViewModel.AccountViewModel
{
    public class VerifyEmailViewModel
    {
        [Required(ErrorMessage = "Yêu cầu nhập Email")]
        [EmailAddress]
        public string Email { get; set; }
    }

}
