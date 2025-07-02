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
    public class ProductImageController : Controller
    {
        private readonly AppDbContext _dataContext;
        private readonly IWebHostEnvironment _webHostEnviroment;
        private readonly UserManager<AppUserModel> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public ProductImageController(AppDbContext context, IWebHostEnvironment webHostEnvironment, UserManager<AppUserModel> userManager, RoleManager<IdentityRole> roleManager)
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

      

        // GET: Admin/Product/AddImages/5
        [HttpGet]
        public async Task<IActionResult> AddImages(int id)
        {
            var product = await _dataContext.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.ProductID == id);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.ProductID = id;
            return View(product);
        }
        // Hành động xem hình ảnh của sản phẩm
        public IActionResult ViewImages(int id)
        {
            // Lấy danh sách hình ảnh của sản phẩm từ cơ sở dữ liệu
            var productImages = _dataContext.ProductImages.Where(pi => pi.ProductId == id).ToList();

            if (productImages == null || !productImages.Any())
            {
                // Hiển thị thông báo nếu không có hình ảnh
                TempData["error"] = "Không tìm thấy hình ảnh cho sản phẩm này.";
                return RedirectToAction("Index", "Product");  // Hoặc chuyển hướng về một trang phù hợp
            }

            return View(productImages);
        }
        // Hành động xóa hình ảnh
        [HttpPost]
        public IActionResult DeleteImages(int[] selectedImages)
        {
            if (selectedImages != null && selectedImages.Length > 0)
            {
                var imagesToDelete = _dataContext.ProductImages.Where(pi => selectedImages.Contains(pi.Id)).ToList();

                _dataContext.ProductImages.RemoveRange(imagesToDelete);
                _dataContext.SaveChanges();

                TempData["success"] = "Đã xóa các hình ảnh đã chọn!";
            }
            else
            {
                TempData["error"] = "Vui lòng chọn ít nhất một hình ảnh để xóa.";
            }

            return RedirectToAction("ViewImages", new { id = selectedImages.FirstOrDefault() }); // Quay lại trang hình ảnh của sản phẩm
        }
        // POST: Admin/Product/AddImages/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddImages(int productId, List<IFormFile> images)
        {
            var product = await _dataContext.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.ProductID == productId);
            if (product == null)
            {
                TempData["error"] = "Sản phẩm không tồn tại!";
                return RedirectToAction("Index");
            }

            // Kiểm tra xem có hình ảnh nào được chọn không
            if (images != null && images.Count > 0)
            {
                foreach (var imageFile in images)
                {
                    if (imageFile.Length > 0)
                    {
                        // Lưu hình ảnh vào thư mục
                        string uploadDir = Path.Combine(_webHostEnviroment.WebRootPath, "media/products");
                        if (!Directory.Exists(uploadDir))
                        {
                            Directory.CreateDirectory(uploadDir); // Tạo thư mục nếu chưa có
                        }

                        string fileName = Path.GetFileNameWithoutExtension(imageFile.FileName)
                 + "_" + DateTime.Now.ToString("yyyyMMddHHmmss")
                 + Path.GetExtension(imageFile.FileName);//file name lưu theo dạnh tên file + thời gian hiện tại

                        string filePath = Path.Combine(uploadDir, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        // Lưu thông tin hình ảnh vào cơ sở dữ liệu
                        var productImage = new ProductImageModel
                        {
                            ProductId = productId,
                            ImageUrl = fileName,
                            CreatedDate = DateTime.Now,
                            UpdatedDate = DateTime.Now
                        };

                        _dataContext.ProductImages.Add(productImage);
                    }
                }

                await _dataContext.SaveChangesAsync();
                TempData["success"] = "Thêm hình ảnh sản phẩm thành công!";
            }
            else
            {
                TempData["error"] = "Vui lòng chọn ít nhất một hình ảnh.";
            }

            return RedirectToAction("Index", new { id = productId });
        }



    }
}
