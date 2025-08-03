using Microsoft.AspNetCore.Identity;

namespace WebBanHang_KhoaLuan.Models
{
    public class AppUserModel: IdentityUser
    {
        public string? FullName { get; set; }
        public string? RoleId { get; set; }
        public string? Address { get; set; }
        public string? ImageUserProfile { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
