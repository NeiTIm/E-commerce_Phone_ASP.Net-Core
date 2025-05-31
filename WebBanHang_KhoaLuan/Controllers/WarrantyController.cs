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
using WebBanHang_KhoaLuan.Models.Repository;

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

        //[Authorize]
        //public async Task<IActionResult> MyPurchases()
        //{
        //    var userId = _userManager.GetUserId(User);

        //    var orderDetails = await _context.OrderDetails
        //        .Include(od => od.Product)
        //        .Include(od => od.ProductVariant)
        //        .Include(od => od.Order)
        //        .Where(od => od.UserId == userId && od.Order.Status == 2) // Completed orders (Status == 2)
        //        .Select(od => new
        //        {
        //            OrderDetail = od,
        //            Warranty = _context.Warranties
        //                .Where(w => w.OrderDetailID == od.OrderDetailId)
        //                .OrderByDescending(w => w.WarrantyStartDate)
        //                .FirstOrDefault()
        //        })
        //        .Select(x => new PurchaseViewModel
        //        {
        //            OrderDetailId = x.OrderDetail.OrderDetailId,
        //            ProductName = x.OrderDetail.Product != null ? x.OrderDetail.Product.Name :
        //                (x.OrderDetail.ProductVariant != null ?
        //                    $"{x.OrderDetail.ProductVariant.VariantName}: {x.OrderDetail.ProductVariant.VariantValue}"
        //                    : string.Empty),
        //            ProductImage = x.OrderDetail.Product?.Image ?? x.OrderDetail.ProductVariant?.ImageURL,
        //            PurchaseDate = x.OrderDetail.Order.CreatedDate,
        //            WarrantyStatus = x.Warranty != null ? x.Warranty.WarrantyStatus : (int?)null,
        //            WarrantyEndDate = x.Warranty != null ? x.Warranty.WarrantyEndDate : (DateTime?)null
        //        })
        //        .ToListAsync();

        //    return View(orderDetails);
        //}

        // GET: Hiển thị form yêu cầu bảo hành
        [Authorize]
        public async Task<IActionResult> RequestWarranty(int orderDetailId)
        {
            var userId = _userManager.GetUserId(User);
            var orderDetail = await _context.OrderDetails
                .Include(od => od.Product)
                .Include(od => od.ProductVariant)
                .FirstOrDefaultAsync(od => od.OrderDetailId == orderDetailId && od.UserId == userId);

            if (orderDetail == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy chi tiết đơn hàng.";
                return NotFound();
            }

            var existingWarranty = await _context.Warranties
                .FirstOrDefaultAsync(w => w.OrderDetailID == orderDetailId && w.WarrantyStatus == 0);

            if (existingWarranty != null)
            {
                TempData["ErrorMessage"] = "Sản phẩm này đã có bảo hành đang hoạt động.";
                return RedirectToAction("MyPurchases");
            }

            var model = new WarrantyRequestViewModel
            {
                OrderDetailId = orderDetailId,
                ProductName = orderDetail.Product?.Name ?? $"{orderDetail.ProductVariant?.VariantName}: {orderDetail.ProductVariant?.VariantValue}",
                ProductImage = orderDetail.Product?.Image ?? orderDetail.ProductVariant?.ImageURL
            };

            return View(model);
        }

        // POST: Xử lý yêu cầu bảo hành
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestWarranty(WarrantyRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = _userManager.GetUserId(User);
            var orderDetail = await _context.OrderDetails
                .FirstOrDefaultAsync(od => od.OrderDetailId == model.OrderDetailId && od.UserId == userId);

            if (orderDetail == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy chi tiết đơn hàng.";
                return NotFound();
            }

            var proofImages = new List<string>();
            if (model.ProofImages != null && model.ProofImages.Length > 0)
            {
                foreach (var file in model.ProofImages)
                {
                    if (file.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/warranty", fileName);
                        Directory.CreateDirectory(Path.GetDirectoryName(filePath));
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                        proofImages.Add($"/uploads/warranty/{fileName}");
                    }
                }
            }

            var warranty = new WarrantyModel
            {
                OrderDetailID = model.OrderDetailId,
                ProductID = orderDetail.ProductId,
                ProductVariantID = orderDetail.ProductVariantId,
                UserID = userId,
                WarrantyStartDate = DateTime.Now,
                WarrantyEndDate = DateTime.Now.AddMonths(12),
                WarrantyStatus = 0, // Active
                ClaimDate = DateTime.Now,
                ClaimDetails = model.ProblemDescription,
                ClaimStatus = "Pending",
                CreatedDate = DateTime.Now,
                ProofImages = string.Join(";", proofImages)
            };

            _context.Warranties.Add(warranty);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Yêu cầu bảo hành đã được gửi thành công!";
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
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin bảo hành hoặc bạn không có quyền xem.";
                return NotFound();
            }

            var model = new WarrantyDetailViewModel
            {
                WarrantyID = warranty.WarrantyID,
                ProductName = warranty.OrderDetail?.Product?.Name ?? $"{warranty.OrderDetail?.ProductVariant?.VariantName}: {warranty.OrderDetail?.ProductVariant?.VariantValue}",
                ProductImage = warranty.OrderDetail?.Product?.Image ?? warranty.OrderDetail?.ProductVariant?.ImageURL,
                UserName = warranty.User?.UserName ?? "N/A",
                WarrantyStartDate = warranty.WarrantyStartDate,
                WarrantyEndDate = warranty.WarrantyEndDate,
                WarrantyStatus = warranty.WarrantyStatus switch
                {
                    0 => "Đang hoạt động",
                    1 => "Hết hạn",
                    2 => "Đã yêu cầu",
                    _ => "Không xác định"
                },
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