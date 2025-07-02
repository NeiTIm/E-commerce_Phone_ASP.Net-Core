using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System.Security.Claims;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]

    [Authorize(Roles = "Admin")] // Chỉ cho phép người dùng có vai trò Admin
    public class DiscountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnviroment;
        private readonly UserManager<AppUserModel> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public DiscountController(AppDbContext context, IWebHostEnvironment webHostEnvironment, UserManager<AppUserModel> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _webHostEnviroment = webHostEnvironment;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index(int pg = 1)
        {
            // Lấy danh sách sản phẩm từ cơ sở dữ liệu, bao gồm Category và Brand
            var products = _context.Products
                                       .OrderByDescending(p => p.ProductID) // Sắp xếp sản phẩm theo ProductID giảm dần
                                       .Include(p => p.Category)
                                       .Include(p => p.Brand)
                                       .Include(p => p.Discounts)
                                       .Include(p => p.InventoryTransactions);



            return View(products);
        }

        // Action để hiển thị trang quản lý giảm giá
        public async Task<IActionResult> ManageDiscounts(int Id)
        {
            var product = await _context.Products
                .Include(p => p.Discounts)
                .FirstOrDefaultAsync(p => p.ProductID == Id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDiscount([Bind("ProductID,DiscountPrice,DiscountStartDate,DiscountEndDate")] DiscountModel discount)
        {
    
            ModelState.Remove("ProductVariantID"); // Loại bỏ ProductVariantID khỏi ModelState nếu không cần thiết
            ModelState.Remove("Product"); // Loại bỏ Product khỏi ModelState nếu không cần thiết
            if (ModelState.IsValid)
            {
                try
                {
                    // Thiết lập các thuộc tính không được bind từ form
                    discount.CreatedDate = DateTime.Now;
                    discount.DiscountPrice = discount.DiscountPrice ?? 0; // Xử lý nullable DiscountPrice
                    discount.ProductVariantID = null; // Giả sử không có biến thể, nếu có thì cần điều chỉnh

                    // Thêm chương trình giảm giá vào database
                    _context.Discounts.Add(discount);
                    await _context.SaveChangesAsync();

                    // Lưu thông báo thành công vào TempData
                    TempData["success"] = "Thêm chương trình giảm giá thành công!";

                    return RedirectToAction("ManageDiscounts", new { Id = discount.ProductID });
                }
                catch (Exception ex)
                {
                    // Nếu có lỗi trong quá trình xử lý, lưu thông báo lỗi vào TempData
                    TempData["error"] = $"Có lỗi xảy ra: {ex.Message}";
                    return RedirectToAction("ManageDiscounts", new { Id = discount.ProductID });
                }
            }
            else
            {
                // Nếu validation thất bại, lưu thông báo lỗi vào TempData
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                TempData["error"] = $"Lỗi dữ liệu: {string.Join(", ", errors)}";
            }

            // Nếu validation thất bại, tải lại sản phẩm và danh sách giảm giá
            var product = await _context.Products
                .Include(p => p.Discounts)
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.ProductID == discount.ProductID);

            if (product == null)
            {
                TempData["error"] = "Sản phẩm không tồn tại!";
                return RedirectToAction("Index", "Product");
            }

            return View("ManageDiscounts", product);
        }

        // Action để hiển thị form chỉnh sửa giảm giá
        public async Task<IActionResult> EditDiscount(int id)
        {
            var discount = await _context.Discounts
                .Include(d => d.Product)
                .FirstOrDefaultAsync(d => d.DiscountID == id);

            if (discount == null)
            {
                return NotFound();
            }

            return View(discount);
        }

        // Action để lưu chỉnh sửa giảm giá
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDiscount(DiscountModel discount)
        {

            ModelState.Remove("ProductVariantID"); // Loại bỏ ProductVariantID khỏi ModelState nếu không cần thiết
            ModelState.Remove("Product"); // Loại bỏ Product khỏi ModelState nếu không cần thiết
            if (ModelState.IsValid)
            {
                try
                {
                    var existingDiscount = await _context.Discounts.FindAsync(discount.DiscountID);

                    if (existingDiscount == null)
                    {
                        return NotFound();
                    }

                    // Cập nhật các trường cần thiết
                    existingDiscount.DiscountPrice = discount.DiscountPrice;
                    existingDiscount.DiscountStartDate = discount.DiscountStartDate;
                    existingDiscount.DiscountEndDate = discount.DiscountEndDate;
                    existingDiscount.UpdatedDate = DateTime.Now;

                    // Lưu thay đổi vào database
                    await _context.SaveChangesAsync();

                    // Lưu thông báo thành công vào TempData
                    TempData["success"] = "Chỉnh sửa giảm giá thành công!";

                    return RedirectToAction("ManageDiscounts", new { Id = discount.ProductID });
                }
                catch (Exception ex)
                {
                    // Nếu có lỗi trong quá trình xử lý, lưu thông báo lỗi vào TempData
                    TempData["error"] = $"Có lỗi xảy ra: {ex.Message}";
                    return RedirectToAction("ManageDiscounts", new { Id = discount.ProductID });
                }
            }
            else
            {
                // Nếu validation thất bại, lưu thông báo lỗi vào TempData
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                TempData["error"] = $"Lỗi dữ liệu: {string.Join(", ", errors)}";
            }

            // Nếu validation thất bại, tải lại sản phẩm và danh sách giảm giá
            var product = await _context.Products
                .Include(p => p.Discounts)
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.ProductID == discount.ProductID);

            if (product == null)
            {
                TempData["error"] = "Sản phẩm không tồn tại!";
                return RedirectToAction("Index", "Product");
            }

            return View(discount);
        }

        // Action để xóa chương trình giảm giá
        public async Task<IActionResult> DeleteDiscount(int id)
        {
            var discount = await _context.Discounts.FindAsync(id);
            if (discount == null)
            {
                return NotFound();
            }

            var productId = discount.ProductID;
            _context.Discounts.Remove(discount);
            await _context.SaveChangesAsync();
            TempData["success"] = "Chỉnh sửa giảm giá thành công!";
            return RedirectToAction("ManageDiscounts", new { Id = productId });
        }





    }
}
