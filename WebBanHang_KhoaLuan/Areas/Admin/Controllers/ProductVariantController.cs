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
    public class ProductVariantController : Controller
    {
        private readonly AppDbContext _dataContext;
        private readonly IWebHostEnvironment _webHostEnviroment;
        private readonly UserManager<AppUserModel> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public ProductVariantController(AppDbContext context, IWebHostEnvironment webHostEnvironment, UserManager<AppUserModel> userManager, RoleManager<IdentityRole> roleManager)
        {
            _dataContext = context;
            _webHostEnviroment = webHostEnvironment;
            _userManager = userManager;
            _roleManager = roleManager;
        }


        public async Task<IActionResult> Index(int pg = 1)
        {
            // Lấy danh sách sản phẩm từ cơ sở dữ liệu, bao gồm Category và Brand
            var products = _dataContext.Products
                                       .OrderByDescending(p => p.ProductID) // Sắp xếp sản phẩm theo ProductID giảm dần
                                       .Include(p => p.Category)
                                       .Include(p => p.Brand)
                                       .Include(p => p.Discounts);
            return View(products);
        }

     

        // GET: Admin/Product/Variants/5
        [HttpGet]
        public async Task<IActionResult> Variants(int id)
        {
            // Tìm sản phẩm theo ID và bao gồm các biến thể
            var product = await _dataContext.Products
                                            .Include(p => p.Variants)  // Bao gồm các biến thể
                                            .FirstOrDefaultAsync(p => p.ProductID == id);
            if (product == null)
            {
                return NotFound();
            }

            // Trả về view với sản phẩm và các biến thể của sản phẩm đó
            return View(product);
        }
        // GET: Admin/Product/AddVariant/5
        [HttpGet]
        public async Task<IActionResult> AddVariant(int id)
        {
            var product = await _dataContext.Products
                                             .Include(p => p.Variants)
                                             .FirstOrDefaultAsync(p => p.ProductID == id);

            var variantModel = new ProductVariantModel
            {
                ProductID = id,
            };

            // Trả về view với thông tin sản phẩm và biến thể
            return View(variantModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddVariant(int id, ProductVariantModel variant, List<IFormFile> variantImages)
        {
            var product = await _dataContext.Products.FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Kiểm tra xem StockQuantity có nhỏ hơn hoặc bằng Quantity của Product không
                if (variant.StockQuantity > product.Quantity)
                {
                    ModelState.AddModelError("StockQuantity", "Số lượng biến thể không thể lớn hơn số lượng sản phẩm");
                    return View(variant);
                }
                variant.ProductID = id;
                variant.CreatedDate = DateTime.Now;
                variant.UpdatedDate = DateTime.Now;
                variant.SoldQuantity = 0; // Khởi tạo số lượng đã bán bằng 0
                // Thêm biến thể vào cơ sở dữ liệu
                _dataContext.ProductVariants.Add(variant);
                await _dataContext.SaveChangesAsync();

                // Xử lý hình ảnh biến thể (ImageUpload)
                if (variant.ImageUpload != null && variant.ImageUpload.Length > 0)
                {
                    string uploadDir = Path.Combine(_webHostEnviroment.WebRootPath, "media/product-variants");
                    string fileName = Path.GetFileNameWithoutExtension(variant.ImageUpload.FileName)
                                       + "_" + DateTime.Now.ToString("yyyyMMddHHmmss")
                                       + Path.GetExtension(variant.ImageUpload.FileName);
                    string filePath = Path.Combine(uploadDir, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await variant.ImageUpload.CopyToAsync(stream);
                    }

                    // Save the image URL/path to the variant
                    variant.ImageURL = fileName;

                    // Update the variant in the database with the image URL
                    _dataContext.ProductVariants.Update(variant);
                    await _dataContext.SaveChangesAsync();
                }

                TempData["success"] = "Biến thể và hình ảnh đã được thêm thành công!";
                return RedirectToAction("Variants", new { id = id });
            }

            return View(variant);
        }

        // GET: Admin/Product/EditVariant/5
        [HttpGet]
        public async Task<IActionResult> EditVariant(int id)
        {
            // Lấy biến thể theo ID
            var variant = await _dataContext.ProductVariants
                                             .FirstOrDefaultAsync(v => v.VariantID == id);

            if (variant == null)
            {
                return NotFound();
            }

            var variantModel = new ProductVariantModel
            {
                VariantID = variant.VariantID,
                ProductID = variant.ProductID,
                VariantName = variant.VariantName,
                VariantValue = variant.VariantValue,
                VariantPrice = variant.VariantPrice,
                StockQuantity = variant.StockQuantity,
                ImageURL = variant.ImageURL
            };

            // Trả về view với thông tin biến thể
            return View(variantModel);
        }

        // POST: Admin/Product/EditVariant/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditVariant(int id, ProductVariantModel variant, List<IFormFile> variantImages)
        {
            if (id != variant.VariantID)
            {
                return NotFound();
            }

            var existingVariant = await _dataContext.ProductVariants
                                                     .FirstOrDefaultAsync(v => v.VariantID == id);

            if (existingVariant == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Cập nhật thông tin biến thể
                existingVariant.VariantName = variant.VariantName;
                existingVariant.VariantValue = variant.VariantValue;
                existingVariant.VariantPrice = variant.VariantPrice;
                existingVariant.StockQuantity = variant.StockQuantity;
                existingVariant.UpdatedDate = DateTime.Now;

                // Xử lý hình ảnh biến thể (ImageUpload)
                if (variant.ImageUpload != null && variant.ImageUpload.Length > 0)
                {
                    string uploadDir = Path.Combine(_webHostEnviroment.WebRootPath, "media/product-variants");
                    string fileName = Path.GetFileNameWithoutExtension(variant.ImageUpload.FileName)
                                       + "_" + DateTime.Now.ToString("yyyyMMddHHmmss")
                                       + Path.GetExtension(variant.ImageUpload.FileName);
                    string filePath = Path.Combine(uploadDir, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await variant.ImageUpload.CopyToAsync(stream);
                    }

                    existingVariant.ImageURL = fileName;  // Lưu tên ảnh vào biến thể
                }

                // Cập nhật biến thể vào cơ sở dữ liệu
                _dataContext.ProductVariants.Update(existingVariant);
                await _dataContext.SaveChangesAsync();

                TempData["success"] = "Biến thể đã được cập nhật thành công!";
                return RedirectToAction("Variants", new { id = existingVariant.ProductID });
            }

            return View(variant);
        }


        // GET: Admin/Product/DeleteVariant/5
        [HttpGet]
        public async Task<IActionResult> DeleteVariant(int id)
        {
            // Lấy biến thể sản phẩm theo ID
            var variant = await _dataContext.ProductVariants
                                             .FirstOrDefaultAsync(v => v.VariantID == id);

            if (variant == null)
            {
                return NotFound();
            }

            // Trả về view xác nhận xóa
            return View(variant);
        }


        // POST: Admin/Product/DeleteVariant/5
        [HttpPost, ActionName("DeleteVariant")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVariantConfirmed(int id)
        {
            var variant = await _dataContext.ProductVariants.FindAsync(id);

            if (variant == null)
            {
                TempData["error"] = "Không tìm thấy biến thể để xóa!";
                return RedirectToAction(nameof(Index));  // Quay lại trang danh sách sản phẩm
            }

            // Xóa hình ảnh nếu có
            if (!string.IsNullOrEmpty(variant.ImageURL))
            {
                string uploadDir = Path.Combine(_webHostEnviroment.WebRootPath, "media/product-variants");
                string oldFileImage = Path.Combine(uploadDir, variant.ImageURL);

                // Kiểm tra xem hình ảnh có tồn tại không trước khi xóa
                if (System.IO.File.Exists(oldFileImage))
                {
                    System.IO.File.Delete(oldFileImage);  // Xóa hình ảnh
                }
            }

            // Xóa biến thể khỏi cơ sở dữ liệu
            _dataContext.ProductVariants.Remove(variant);
            await _dataContext.SaveChangesAsync();

            TempData["success"] = "Đã xóa biến thể thành công!";
            return RedirectToAction("Variants", new { id = variant.ProductID });  // Quay lại trang xem biến thể của sản phẩm
        }

       








    }
}
