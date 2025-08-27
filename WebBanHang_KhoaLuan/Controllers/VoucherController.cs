using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.ViewModel.VoucherViewModel;
using System.Security.Claims;
using WebBanHang_KhoaLuan.Models.Reponsitory;
using Microsoft.AspNetCore.Authorization;

namespace WebBanHang_KhoaLuan.Controllers
{
    
    public class VoucherController : Controller
    {
        private readonly UserManager<AppUserModel> _userManager;
        private readonly SignInManager<AppUserModel> _signInManager;
        private readonly AppDbContext _context;

        public VoucherController(UserManager<AppUserModel> userManager, SignInManager<AppUserModel> signInManager, AppDbContext dataContext)
        {
            // Khởi tạo các dịch vụ cần thiết
            _userManager = userManager;
            _signInManager = signInManager;
            _context = dataContext;
        }

        // Hiển thị danh sách voucher có thể đổi và điểm hiện tại
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var wallet = await _context.UserPointWallets.FirstOrDefaultAsync(w => w.UserID == user.Id);
            var vouchers = await _context.Vouchers.Where(v => v.Status).ToListAsync();

            var model = new RewardsViewModel
            {
                UserPoints = wallet?.Points ?? 0,
                AvailableVouchers = vouchers
            };
            return View(model);
        }

        // Đổi voucher
        [HttpPost]
        public async Task<IActionResult> Redeem(int voucherId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var wallet = await _context.UserPointWallets.FirstOrDefaultAsync(w => w.UserID == user.Id);
            var voucher = await _context.Vouchers.FindAsync(voucherId);

            if (wallet == null || voucher == null || !voucher.Status)
                return BadRequest("Thông tin không hợp lệ.");

            if (wallet.Points < voucher.RequiredPoints)
                return BadRequest("Bạn không đủ điểm để đổi voucher này.");

            // Trừ điểm
            wallet.Points -= (int)voucher.RequiredPoints;

            // Tạo UserVoucher mới
            var userVoucher = new UserVoucherModel
            {
                UserID = user.Id,
                VoucherID = voucher.VoucherID,
                ReceivedDate = DateTime.Now,
                Status = "Available"
            };

            _context.UserVouchers.Add(userVoucher);
            _context.UserPointWallets.Update(wallet);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }



        public IActionResult UserInfo()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Get logged-in user ID
            var vouchers = _context.UserVouchers
                .Include(v => v.Voucher)// Include voucher details
                .Include(v => v.Voucher.UserVouchers) // Include related VoucherProducts
                .Include(v => v.Voucher.VoucherProducts)
                    .ThenInclude(vp => vp.Product) // Include related Products
                .Where(v => v.UserID == userId)
                .ToList();
            var pointWallet = _context.UserPointWallets
                .FirstOrDefault(p => p.UserID == userId);
            var userName = User.Identity.Name; // Or fetch from AppUserModel

            var model = new UserInfoViewModel
            {
                Vouchers = vouchers,
                PointWallet = pointWallet ?? new UserPointWalletModel { UserID = userId, Points = 0 },
                UserName = userName
            };
            return View(model);
        }

    }
}
