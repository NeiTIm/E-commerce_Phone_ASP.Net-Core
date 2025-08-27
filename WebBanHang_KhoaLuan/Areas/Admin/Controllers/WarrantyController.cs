using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using WebBanHang_KhoaLuan.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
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

        public async Task<IActionResult> Index(string searchString, int? status)
        {
            var warranties = _context.Warranties
                .Include(w => w.Product)
                .Include(w => w.ProductVariant)
                .Include(w => w.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                warranties = warranties.Where(w => w.Product.Name.Contains(searchString) || w.ProductVariant.VariantName.Contains(searchString));
            }

            if (status.HasValue)
            {
                warranties = warranties.Where(w => w.WarrantyStatus == status.Value);
            }

            return View(await warranties.ToListAsync());
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Detail(int id)
        {
            var warranty = await _context.Warranties
                .Include(w => w.Product)
                .Include(w => w.ProductVariant)
                .Include(w => w.User)
                .FirstOrDefaultAsync(w => w.WarrantyID == id);

            if (warranty == null)
            {
                return NotFound();
            }

            return View(warranty);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ProcessClaim(int id)
        {
            var warranty = await _context.Warranties.FindAsync(id);
            if (warranty == null)
            {
                return NotFound();
            }
            return View(warranty);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ProcessClaim(int id, string claimStatus, string? rejectionReason)
        {
            var warranty = await _context.Warranties.FindAsync(id);
            if (warranty == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var claimedBy = user?.UserName ?? "Admin";

            warranty.ClaimStatus = claimStatus;
            warranty.ClaimedBy = claimedBy;
            warranty.UpdatedDate = DateTime.Now;
            warranty.RejectionReason = rejectionReason;

            _context.Update(warranty);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }



        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var warranty = await _context.Warranties.FindAsync(id);
            if (warranty == null)
            {
                return NotFound();
            }
            return View(warranty);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(WarrantyModel warranty)
        {
            if (ModelState.IsValid)
            {
                warranty.UpdatedDate = DateTime.Now;
                _context.Update(warranty);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(warranty);
        }
    }
}
