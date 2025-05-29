using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebBanHang_KhoaLuan.Models.Repository;
using WebBanHang_KhoaLuan.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class WarrantyController : Controller
    {
        private readonly UserManager<AppUserModel> _userManager;
        private readonly SignInManager<AppUserModel> _signInManager;
        private readonly AppDbContext _context;

        public WarrantyController(UserManager<AppUserModel> userManager, SignInManager<AppUserModel> signInManager, AppDbContext dataContext)
        {
            // Khởi tạo các dịch vụ cần thiết
            _userManager = userManager;
            _signInManager = signInManager;
            _context = dataContext;
        }

        [Authorize] // Yêu cầu đăng nhập
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var warranties = await _context.Warranties
                .Include(w => w.Product)
                .Include(w => w.ProductVariant)
                .Where(w => w.UserID == userId)
                .ToListAsync();
            return View(warranties);
        }
        [Authorize]
        public async Task<IActionResult> CreateClaim(int id)
        {
            var warranty = await _context.Warranties.FindAsync(id);
            if (warranty == null || warranty.UserID != User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value)
            {
                return NotFound();
            }
            return View(warranty);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateClaim(int id, string claimDetails)
        {
            var warranty = await _context.Warranties.FindAsync(id);
            if (warranty == null || warranty.UserID != User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value)
            {
                return NotFound();
            }

            warranty.ClaimDetails = claimDetails;
            warranty.ClaimStatus = "Pending";
            warranty.ClaimDate = DateTime.Now;
            warranty.WarrantyStatus = 2; // Claimed
            _context.Update(warranty);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}
