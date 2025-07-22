using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models.ViewModel.AccountViewModel
{
    public class ChangePasswordViewModel
    {
        // Email không phải là một trường bắt buộc trong chức năng thay đổi mật khẩu.
        // Tuy nhiên, nếu bạn muốn xác thực lại email, có thể giữ lại trường này.
        [Required(ErrorMessage = "Yêu cầu nhập Email")]
        [EmailAddress]
        public string Email { get; set; }

       
      
        [Display(Name = "Mật khẩu hiện tại")]
        public string? CurrentPassword { get; set; }

        // Mật khẩu mới
        [Required(ErrorMessage = "Yêu cầu nhập Mật khẩu")]
        [StringLength(40, MinimumLength = 6, ErrorMessage = "Mật khẩu phải từ 6 ký tự trở lên và không được vượt quá 40 ký tự," +
        " và phải bao gồm 1 ký tự IN HOA,1 ký tự đặc biệt(!,@,#,$,%,^,&,*,...), và phải có số 0-9")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu mới")]
       
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Xác nhận mật khẩu là bắt buộc")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Mật khẩu và xác nhận mật khẩu không khớp")]
        [Display(Name = "Xác nhận mật khẩu")]
        public string ConfirmNewPassword { get; set; }

        // Token dùng để xác thực quá trình thay đổi mật khẩu (nếu có)
        public string? Token { get; set; }
    }

}
