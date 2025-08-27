using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.ViewModel.WarrantyViewModel;
using Microsoft.AspNetCore.Identity;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Controllers
{
   
    public class WarrantyController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUserModel> _userManager;

        public WarrantyController(AppDbContext context, UserManager<AppUserModel> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        [HttpGet]
        public async Task<IActionResult> RequestWarranty(int id)
        {
            var warranty = await _context.Warranties.FindAsync(id);
            if (warranty == null || warranty.WarrantyEndDate < DateTime.Now)
            {
                TempData["Error"] = "Sản phẩm đã hết hạn bảo hành.";
                return RedirectToAction("WarrantyDetail", new { id });
            }

            var model = new WarrantyClaimViewModel
            {
                WarrantyID = warranty.WarrantyID
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestWarranty(WarrantyClaimViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            var warranty = await _context.Warranties
                .FirstOrDefaultAsync(w => w.WarrantyID == model.WarrantyID && w.UserID == user.Id);

            if (warranty == null || warranty.WarrantyEndDate < DateTime.Now)
                return NotFound("Bản ghi bảo hành không tồn tại hoặc đã hết hạn.");


            // 🧹 Bước 1: Xóa các ảnh cũ (nếu có)
            if (!string.IsNullOrEmpty(warranty.ProofImages))
            {
                var imagePaths = warranty.ProofImages.Split(';', StringSplitOptions.RemoveEmptyEntries);
                foreach (var relativePath in imagePaths)
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath.TrimStart('/'));
                    if (System.IO.File.Exists(path))
                    {
                        System.IO.File.Delete(path);
                    }
                }
            }

            // 📸 Bước 2: Upload ảnh mới nếu có
            string proofImages = "";
            if (model.ProofFiles != null && model.ProofFiles.Any())
            {
                foreach (var file in model.ProofFiles)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    var relativePath = $"media/warranty/{fileName}";
                    var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "media", "warranty", fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    proofImages += $"/{relativePath};";
                }
            }

            // 📝 Bước 3: Cập nhật thông tin yêu cầu bảo hành
            warranty.ClaimDate = DateTime.Now;
            warranty.ClaimDetails = model.ClaimDetails;
            warranty.ClaimStatus = "Pending";
            warranty.ProofImages = proofImages;
            warranty.UpdatedDate = DateTime.Now;
            warranty.ClaimedBy = null;

            _context.Update(warranty);
            await _context.SaveChangesAsync();

            return RedirectToAction("MyWarranties");
        }






        // GET: Danh sách bảo hành của người dùng
        [Authorize]
        public async Task<IActionResult> MyWarranties()
        {
            var userId = _userManager.GetUserId(User);
            var warranties = await _context.Warranties
                .Include(w => w.OrderDetail)
                .Include(w => w.Product)
                .Include(w => w.ProductVariant)
                .Where(w => w.UserID == userId)
                .OrderByDescending(w => w.CreatedDate)
                .ToListAsync();
            foreach (var w in warranties)
            {
                if (w.WarrantyEndDate == w.WarrantyStartDate)
                    w.WarrantyStatus = 0; // Đang xử lý
                else if (!string.IsNullOrEmpty(w.ClaimStatus))
                    w.WarrantyStatus = 3; // Đã chấp nhận
                else if (DateTime.Now > w.WarrantyEndDate)
                    w.WarrantyStatus = 2; // Hết hạn
                else
                    w.WarrantyStatus = 1; // Còn hạn


                _context.Update(w);
            }
            await _context.SaveChangesAsync();
            return View(warranties);
        }

        // GET: Chi tiết bảo hành
        [Authorize]
        public async Task<IActionResult> WarrantyDetail(int id)
        {
            var userId = _userManager.GetUserId(User);
            var warranty = await _context.Warranties
                .Include(w => w.OrderDetail)
                    .ThenInclude(od => od.Product)
                .Include(w => w.OrderDetail)
                    .ThenInclude(od => od.ProductVariant)
                .Include(w => w.User)
                .FirstOrDefaultAsync(w => w.WarrantyID == id && w.UserID == userId);

            if (warranty == null)
                return NotFound();

            if (warranty.WarrantyEndDate == warranty.WarrantyStartDate)
                warranty.WarrantyStatus = 0; // Đang xử lý
            else if (!string.IsNullOrEmpty(warranty.ClaimStatus))
                warranty.WarrantyStatus = 3; // Đã chấp nhận
            else if (DateTime.Now > warranty.WarrantyEndDate)
                warranty.WarrantyStatus = 2; // Hết hạn
            else
                warranty.WarrantyStatus = 1; // Còn hạn


            _context.Update(warranty);
            await _context.SaveChangesAsync();

            var model = new WarrantyDetailViewModel
            {
                WarrantyID = warranty.WarrantyID,
                ProductID = warranty.ProductID,
                ProductName = warranty.OrderDetail?.Product?.Name,
                ProductImage = warranty.OrderDetail?.Product?.Image,

                ProductVariantID = warranty.ProductVariantID,
                VariantName = warranty.OrderDetail?.ProductVariant?.VariantName,
                VariantValue = warranty.OrderDetail?.ProductVariant?.VariantValue,
                VariantImage = warranty.OrderDetail?.ProductVariant?.ImageURL,
                UserName = warranty.User?.UserName ?? "N/A",
                WarrantyStartDate = warranty.WarrantyStartDate,
                WarrantyEndDate = warranty.WarrantyEndDate,
                WarrantyStatus = warranty.WarrantyStatus,
                ClaimDate = warranty.ClaimDate,
                ClaimDetails = warranty.ClaimDetails,
                ClaimStatus = warranty.ClaimStatus ?? "Chưa có yêu cầu",
                ProofImages = warranty.GetProofImageList(),
                CreatedDate = warranty.CreatedDate,
                UpdatedDate = warranty.UpdatedDate,
                ClaimedBy = warranty.ClaimedBy ?? "Chưa có nhân viên xử lý"
            };

            return View(model);
        }
    }
}