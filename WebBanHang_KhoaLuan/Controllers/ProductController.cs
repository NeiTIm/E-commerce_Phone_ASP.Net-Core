using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Repository;
using WebBanHang_KhoaLuan.Models.ViewModel.ProductViewModel;
using WebBanHang_KhoaLuan.Models.ViewModels;

namespace WebBanHang_KhoaLuan.Controllers
{
	public class ProductController : Controller
	{
		private readonly AppDbContext _dataContext;
        private readonly UserManager<AppUserModel> _userManager;
        public ProductController(AppDbContext context, UserManager<AppUserModel> userManager)
		{
			_dataContext = context;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int productId, int rating, string comment)
        {
            // Lấy UserID (GUID) của người dùng đã đăng nhập
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy Id từ ClaimsPrincipal

            // Kiểm tra xem người dùng có đăng nhập hay không
            if (string.IsNullOrEmpty(userId))
            {
                TempData["error"] = "Bạn cần đăng nhập để đánh giá sản phẩm.";
                return RedirectToAction("Login", "Account");
            }

            // Kiểm tra xem người dùng có tồn tại trong AspNetUsers không
            var userExists = await _dataContext.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                TempData["error"] = "Người dùng không hợp lệ.";
                return RedirectToAction("Index", "Home");
            }

            var review = new ReviewModel
            {
                ProductID = productId,
                UserID = userId, // Sử dụng GUID từ ClaimsPrincipal
                Rating = rating,
                Comment = comment,
                CreatedDate = DateTime.Now
            };

            _dataContext.Reviews.Add(review);
            await _dataContext.SaveChangesAsync();
            TempData["success"] = "Đánh giá sản phẩm thành công.";
            // Chuyển hướng về chi tiết sản phẩm sau khi bình luận thành công
            return RedirectToAction("Details", new { id = productId });
        }


        public async Task<IActionResult> Index()
		{
			var products = await _dataContext.Products.ToListAsync();
			return View(products);
		}


        public async Task<IActionResult> Details(int Id)
        {
            if (Id <= 0) return RedirectToAction("Index");

            var productsById = await _dataContext.Products
                 .Include(p => p.Brand)  // Bao gồm Brand để có thể hiển thị
                .Include(p => p.Category)  // Bao gồm Category để có thể hiển thị
                .Include(p => p.Variants)  // Bao gồm cả Variants để nạp biến thể cùng với sản phẩm
                .Include(p => p.ProductImages)  // Bao gồm cả ProductImages để nạp hình ảnh cùng với sản phẩm
              .Include(p => p.Reviews)  // Bao gồm các bình luận của sản phẩm
                  .ThenInclude(r => r.User) // Bao gồm User để lấy thông tin người dùng (Email)
                .FirstOrDefaultAsync(p => p.ProductID == Id);

            if (productsById == null)
            {
                TempData["error"] = "Sản phẩm không tồn tại.";
                return RedirectToAction("Index", "Home");
            }

            var relatedProducts = await _dataContext.Products
                .Where(p => p.CategoryID == productsById.CategoryID && p.ProductID != productsById.ProductID)
                .Take(4)
                .ToListAsync();

            ViewBag.RelatedProducts = relatedProducts;

            

            return View(productsById);
        }


       


       
        public IActionResult BestSellers()
        {
           

            return View();
        }





    }
}
