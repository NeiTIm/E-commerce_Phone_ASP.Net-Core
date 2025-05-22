using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using WebBanHang_KhoaLuan.Models;

namespace WebBanHang_KhoaLuan.Service.Users
{
    public interface IUserService
    {
        Task<(string imageUserProfile, string userName, string userEmail)> GetUserInfoAsync(ClaimsPrincipal user);
    }

    public class UserService : IUserService
    {
        private readonly UserManager<AppUserModel> _userManager; // Sử dụng ApplicationUser thay vì AppDbContext

        public UserService(UserManager<AppUserModel> userManager)
        {
            _userManager = userManager;
        }

        public async Task<(string imageUserProfile, string userName, string userEmail)> GetUserInfoAsync(ClaimsPrincipal user)
        {
            var appUser = await _userManager.GetUserAsync(user);
            string imageUserProfile = "/images/default-avatar.png";
            string userName = "Guest";
            string userEmail = string.Empty;

            if (appUser != null)
            {
                imageUserProfile = appUser.ImageUserProfile ?? "/images/default-avatar.png";
                userName = appUser.UserName;
                userEmail = appUser.Email;
            }

            return (imageUserProfile, userName, userEmail);
        }
    }
}
