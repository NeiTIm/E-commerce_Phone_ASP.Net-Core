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
		public ProductController(AppDbContext context)
		{
			_dataContext = context;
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


        public async Task<IActionResult> Search(string searchTerm)
		{
			var products = await _dataContext.Products
				.Where(p => p.Name.Contains(searchTerm) || p.Description.Contains(searchTerm))
				.ToListAsync();
			ViewBag.Keyword=searchTerm;
			return View(products);
		}
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> CommentProduct(int productId, string name, string email, string comment, int star, AppUserModel user)
        //{
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy userId của người dùng đã đăng nhập
        //    if (ModelState.IsValid)
        //    {
        //        // Kiểm tra các thông tin không được để trống
        //        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(comment))
        //        {
        //            TempData["error"] = "Thông tin không thể để trống.";
        //            return RedirectToAction("Details", new { id = productId });
        //        }

        //        // Tạo một đối tượng RatingModel mới
        //        var rating = new RatingModel
        //        {
        //            ProductId = productId,
        //            Name = name,
        //            Email = email,
        //            Comment = comment,
        //            Star = star.ToString(),
        //            Time = DateTime.Now // Gán thời gian hiện tại cho đánh giá
        //        };

        //        // Lưu đánh giá vào cơ sở dữ liệu
        //        _dataContext.Ratings.Add(rating);
        //        await _dataContext.SaveChangesAsync();

        //        // Thông báo thành công
        //        TempData["success"] = "Đánh giá của bạn đã được ghi nhận.";
        //        return RedirectToAction("Details", new { id = productId });
        //    }

        //    // Thông báo lỗi nếu không hợp lệ
        //    TempData["error"] = "Có lỗi xảy ra. Vui lòng kiểm tra lại thông tin đánh giá.";
        //    return RedirectToAction("Details", new { id = productId });
        //}
        public IActionResult BestSellers()
        {
           

            return View();
        }





    }
}
