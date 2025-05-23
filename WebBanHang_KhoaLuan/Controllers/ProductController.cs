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

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> AddReview(int productId, int rating, string comment)
        //{
        //    // Lấy UserID (GUID) của người dùng đã đăng nhập
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy Id từ ClaimsPrincipal

        //    // Kiểm tra xem người dùng có đăng nhập hay không
        //    if (string.IsNullOrEmpty(userId))
        //    {
        //        TempData["error"] = "Bạn cần đăng nhập để đánh giá sản phẩm.";
        //        return RedirectToAction("Login", "Account");
        //    }

        //    // Kiểm tra xem người dùng có tồn tại trong AspNetUsers không
        //    var userExists = await _dataContext.Users.AnyAsync(u => u.Id == userId);
        //    if (!userExists)
        //    {
        //        TempData["error"] = "Người dùng không hợp lệ.";
        //        return RedirectToAction("Index", "Home");
        //    }

        //    var review = new ReviewModel
        //    {
        //        ProductID = productId,
        //        UserID = userId, // Sử dụng GUID từ ClaimsPrincipal
        //        Rating = rating,
        //        Comment = comment,
        //        CreatedDate = DateTime.Now
        //    };

        //    _dataContext.Reviews.Add(review);
        //    await _dataContext.SaveChangesAsync();
        //    TempData["success"] = "Đánh giá sản phẩm thành công.";
        //    // Chuyển hướng về chi tiết sản phẩm sau khi bình luận thành công
        //    return RedirectToAction("Details", new { id = productId });
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReview(int reviewId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var review = await _dataContext.Reviews
                .FirstOrDefaultAsync(r => r.ReviewID == reviewId && r.UserID == userId);

            if (review == null)
            {
                TempData["error"] = "Không tìm thấy đánh giá của bạn.";
                return RedirectToAction("Index", "Home");
            }

            _dataContext.Reviews.Remove(review);
            await _dataContext.SaveChangesAsync();

            TempData["success"] = "Đánh giá của bạn đã được xóa.";
            return RedirectToAction("Details", new { id = review.ProductID });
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

            // Kiểm tra xem người dùng đã có đánh giá cho sản phẩm chưa
            var existingReview = await _dataContext.Reviews
                .FirstOrDefaultAsync(r => r.ProductID == productId && r.UserID == userId);

            if (existingReview != null)
            {
                // Nếu người dùng đã đánh giá, sửa đánh giá thay vì thêm mới
                existingReview.Rating = rating;
                existingReview.Comment = comment;
                existingReview.UpdatedDate = DateTime.Now; // Tùy chọn: Bạn có thể cập nhật ngày tạo nếu muốn

                _dataContext.Reviews.Update(existingReview);
                TempData["success"] = "Cập nhật đánh giá sản phẩm thành công.";
            }
            else
            {
                // Nếu chưa có đánh giá, tạo mới
                var review = new ReviewModel
                {
                    ProductID = productId,
                    UserID = userId, // Sử dụng GUID từ ClaimsPrincipal
                    Rating = rating,
                    Comment = comment,
                    CreatedDate = DateTime.Now
                };

                _dataContext.Reviews.Add(review);
                TempData["success"] = "Đánh giá sản phẩm thành công.";
            }

            await _dataContext.SaveChangesAsync();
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
            // Lấy giỏ hàng từ session
            List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            // Tính tổng số lượng sản phẩm trong giỏ hàng
            int cartItemCount = cartItems.Sum(x => x.Quantity);

            // Lưu số lượng sản phẩm trong ViewBag để hiển thị trên giao diện
            ViewBag.CartItemCount = cartItemCount;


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
            // Lấy UserId của người dùng đã đăng nhập
            var userId = User.Identity.IsAuthenticated
                ? _userManager.GetUserId(User)
                : null;

            // Truy vấn lịch sử sản phẩm đã xem
            var history = await _dataContext.ProductViewHistories
                .Where(h => h.UserID == userId)
                .OrderByDescending(h => h.ViewedDate)
                .Include(h => h.Product)
                .ToListAsync();

            // Lấy danh sách 5 sản phẩm gần nhất
            var historyView = history.Select(h => h.Product).Take(Range.All).ToList();

            // Gán vào ViewBag
            ViewBag.HistoryView = historyView;


            return View(productsById);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteViewHistory(int productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "Bạn cần đăng nhập để xóa lịch sử." });
            }

            var productHistory = await _dataContext.ProductViewHistories
                .FirstOrDefaultAsync(h => h.UserID == userId && h.ProductID == productId);

            if (productHistory != null)
            {
                _dataContext.ProductViewHistories.Remove(productHistory);
                await _dataContext.SaveChangesAsync();
                return Json(new { success = true, message = "Đã xóa sản phẩm khỏi lịch sử xem." });
            }
            else
            {
                return Json(new { success = false, message = "Sản phẩm không có trong lịch sử xem của bạn." });
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteAllViewHistory()
        {
            // Lấy UserID (GUID) của người dùng đã đăng nhập
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Kiểm tra xem người dùng có đăng nhập hay không
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "Bạn cần đăng nhập để xóa lịch sử." });
            }

            // Lấy tất cả các sản phẩm đã xem của người dùng
            var userHistory = await _dataContext.ProductViewHistories
                .Where(h => h.UserID == userId)
                .ToListAsync();

            if (userHistory.Any())
            {
                _dataContext.ProductViewHistories.RemoveRange(userHistory);
                await _dataContext.SaveChangesAsync();
                return Json(new { success = true, message = "Đã xóa toàn bộ lịch sử xem của bạn." });
            }
            else
            {
                return Json(new { success = false, message = "Không có sản phẩm nào trong lịch sử xem của bạn." });
            }
        }

        public async Task<IActionResult> DiscountedProducts()
        {
            // Lấy danh sách tất cả các sản phẩm có DiscountPrice khác null và lớn hơn 0
            var productsWithDiscount = await _dataContext.Products
                .Where(p => p.DiscountPrice.HasValue && p.DiscountPrice.Value > 0)
                .ToListAsync();

            // Truyền dữ liệu vào ViewBag
            ViewBag.BestSellers = productsWithDiscount;

            return View();
        }


        //public void UpdateDiscountPrice(ProductModel product)
        //{
        //    // Kiểm tra xem sản phẩm có giảm giá không và ngày giảm giá có hợp lệ không
        //    if (product.DiscountStartDate.HasValue && product.DiscountEndDate.HasValue)
        //    {
        //        DateTime currentDate = DateTime.Now;

        //        // Nếu hiện tại nằm trong khoảng thời gian giảm giá, giữ giá giảm
        //        if (currentDate >= product.DiscountStartDate.Value && currentDate <= product.DiscountEndDate.Value)
        //        {
        //            // Giữ giá giảm
        //            if (product.DiscountPrice == null || product.DiscountPrice >= product.Price)
        //            {
        //                product.DiscountPrice = product.Price * 0.8m;  // Ví dụ giảm 20%
        //            }
        //        }
        //        else
        //        {
        //            // Nếu hết thời gian giảm giá, đưa giá về gốc
        //            product.DiscountPrice = null;  // Đặt lại giá giảm
        //        }
        //    }
        //    else
        //    {
        //        // Nếu không có ngày giảm giá, đặt giá giảm là null
        //        product.DiscountPrice = null;
        //    }
        //}

        //public ProductModel GetProductById(int productId)
        //{
        //    var product = _dataContext.Products
        //                              .Include(p => p.Brand)
        //                              .Include(p => p.Category)
        //                              .FirstOrDefault(p => p.ProductID == productId);

        //    if (product != null)
        //    {
        //        // Kiểm tra và cập nhật giá giảm
        //        UpdateDiscountPrice(product);
        //    }

        //    return product;
        //}




        public IActionResult BestSellers()
        {
           

            return View();
        }





    }
}
