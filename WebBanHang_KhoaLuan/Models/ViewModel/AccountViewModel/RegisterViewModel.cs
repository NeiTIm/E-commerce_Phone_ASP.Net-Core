using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models.ViewModel.AccountViewModel
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Yêu cầu nhập Tên")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Yêu cầu nhập Email")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Yêu cầu nhập Mật khẩu")]
        [StringLength(40,MinimumLength =6,ErrorMessage ="Mật khẩu phải từ 6 ký tự trở lên và không được vượt quá 40 ký tự," +
        " và phải bao gồm 1 ký tự IN HOA,1 ký tự đặc biệt(!,@,#,$,%,^,&,*,...), và phải có số 0-9")]
        [DataType(DataType.Password)]
       
        public string Password { get; set; }
        
        [Required(ErrorMessage = "Xác nhận mật khẩu là bắt buộc")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Mật khẩu và xác nhận mật khẩu không khớp")]
        [Display(Name = "Xác nhận mật khẩu")]
        public string ConfirmPassword { get; set; }

        // Số điện thoại với regex cho số điện thoại Việt Nam
        [Required(ErrorMessage = "Yêu cầu nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [RegularExpression(@"^(0[3|5|7|8|9])+([0-9]{8})$", ErrorMessage = "Số điện thoại không hợp lệ. Vui lòng nhập đúng số điện thoại của Việt Nam.")]
        [Display(Name = "Số điện thoại")]
        public string PhoneNumber { get; set; }
    }


}
