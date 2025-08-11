using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;
using WebBanHang_KhoaLuan.Models.Repository;

using WebBanHang_KhoaLuan.Models.ViewModel.ProductViewModel;
using WebBanHang_KhoaLuan.Models.ViewModels;
using WebBanHang_KhoaLuan.Service.Recommendation;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class ProductController : Controller
    {
       
        private readonly AppDbContext _dataContext;
        private readonly UserManager<AppUserModel> _userManager;
        public ProductController(AppDbContext context, UserManager<AppUserModel> userManager )
        {
            _dataContext = context;
            _userManager = userManager;
          
        }






        public async Task<IActionResult> VoucherProducts()
        {
            var currentDate = DateTime.Now;

            // Query products with active vouchers
            var products = await _dataContext.VoucherProducts
                .Include(vp => vp.Product)
                    .ThenInclude(p => p.Category)
                .Include(vp => vp.Product)
                    .ThenInclude(p => p.Brand)
                .Include(vp => vp.Product)
                    .ThenInclude(p => p.Discounts)
                .Include(vp => vp.Voucher)
                .Where(vp => vp.Voucher.StartDate <= currentDate &&
                            (vp.Voucher.EndDate == null || vp.Voucher.EndDate >= currentDate))
                .Select(vp => vp.Product)
                .Distinct()
                .OrderBy(p => p.Name)
                .ToListAsync();

            return View(products);
        }





        // Tính trung bình số sao của sản phẩm
        public async Task<double> GetAverageRating(int productId)
        {
            var ratings = await _dataContext.Ratings
                .Where(r => r.ProductID == productId)
                .ToListAsync();

            if (ratings == null || !ratings.Any())
            {
                return 0; // Nếu không có đánh giá, trả về 0
            }

            double averageRating = ratings.Average(r => r.Rating);
            return Math.Round(averageRating, 1); // Làm tròn đến 1 chữ số thập phân
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> AddRating(int productId, int rating)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        TempData["error"] = "Dữ liệu không hợp lệ.";
        //        return RedirectToAction("Details", new { id = productId });
        //    }

        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    if (string.IsNullOrEmpty(userId))
        //    {
        //        TempData["error"] = "Bạn cần đăng nhập để đánh giá sản phẩm.";
        //        return RedirectToAction("Login", "Account");
        //    }

        //    // Kiểm tra người dùng tồn tại
        //    var userExists = await _dataContext.Users.AnyAsync(u => u.Id == userId);
        //    if (!userExists)
        //    {
        //        TempData["error"] = "Người dùng không hợp lệ.";
        //        return RedirectToAction("Index", "Home");
        //    }

        //    // ✅ Chỉ cho phép khi đã mua và đơn đã giao thành công (Status = 3)
        //    var isVerifiedPurchase = await _dataContext.Orders
        //        .AnyAsync(o => o.UserId == userId
        //                    && o.OrderDetails.Any(od => od.ProductId == productId)
        //                    && o.Status == 3);

        //    if (!isVerifiedPurchase)
        //    {
        //        TempData["error"] = "Bạn chỉ có thể đánh giá sản phẩm sau khi đã mua và nhận hàng.";
        //        return RedirectToAction("Details", new { id = productId });
        //    }

        //    // Kiểm tra đã có đánh giá chưa
        //    var existingRating = await _dataContext.Ratings
        //        .FirstOrDefaultAsync(r => r.ProductID == productId && r.UserID == userId);

        //    if (existingRating != null)
        //    {
        //        existingRating.Rating = rating;
        //        existingRating.IsVerifiedPurchase = true;
        //        existingRating.UpdatedDate = DateTime.Now;
        //        _dataContext.Ratings.Update(existingRating);
        //        TempData["success"] = "Cập nhật đánh giá sao thành công.";
        //    }
        //    else
        //    {
        //        var newRating = new RatingModel
        //        {
        //            ProductID = productId,
        //            UserID = userId,
        //            Rating = rating,
        //            IsVerifiedPurchase = true,
        //            CreatedDate = DateTime.Now
        //        };
        //        _dataContext.Ratings.Add(newRating);
        //        TempData["success"] = "Thêm đánh giá sao thành công.";
        //    }

        //    await _dataContext.SaveChangesAsync();
        //    return RedirectToAction("Details", new { id = productId });
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddRating(int productId, int rating)
        {
            if (!ModelState.IsValid)
            {
                TempData["error"] = "Dữ liệu không hợp lệ.";
                return RedirectToAction("Details", new { id = productId });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                TempData["error"] = "Bạn cần đăng nhập để đánh giá sản phẩm.";
                return RedirectToAction("Login", "Account");
            }

            // Kiểm tra xem người dùng có tồn tại không
            var userExists = await _dataContext.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                TempData["error"] = "Người dùng không hợp lệ.";
                return RedirectToAction("Index", "Home");
            }

            // Kiểm tra xem người dùng đã mua sản phẩm chưa
            var isVerifiedPurchase = await _dataContext.Orders
                .AnyAsync(o => o.UserId == userId && o.OrderDetails.Any(od => od.ProductId == productId));

            var existingRating = await _dataContext.Ratings
                .FirstOrDefaultAsync(r => r.ProductID == productId && r.UserID == userId);

            if (existingRating != null)
            {
                // Cập nhật đánh giá
                existingRating.Rating = rating;
                existingRating.IsVerifiedPurchase = isVerifiedPurchase;
                existingRating.UpdatedDate = DateTime.Now;
                _dataContext.Ratings.Update(existingRating);
                TempData["success"] = "Cập nhật đánh giá sao thành công.";
            }
            else
            {
                // Thêm mới đánh giá
                var newRating = new RatingModel
                {
                    ProductID = productId,
                    UserID = userId,
                    Rating = rating,
                    IsVerifiedPurchase = isVerifiedPurchase,
                    CreatedDate = DateTime.Now
                };
                _dataContext.Ratings.Add(newRating);
                TempData["success"] = "Thêm đánh giá sao thành công.";
            }

            await _dataContext.SaveChangesAsync();
            return RedirectToAction("Details", new { id = productId });
        }
        // Xóa đánh giá sao
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRating(int ratingId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                TempData["error"] = "Bạn cần đăng nhập để xóa đánh giá.";
                return RedirectToAction("Login", "Account");
            }

            var rating = await _dataContext.Ratings
                .FirstOrDefaultAsync(r => r.RatingID == ratingId && r.UserID == userId);

            if (rating == null)
            {
                TempData["error"] = "Không tìm thấy đánh giá của bạn.";
                return RedirectToAction("Index", "Home");
            }

            _dataContext.Ratings.Remove(rating);
            await _dataContext.SaveChangesAsync();
            TempData["success"] = "Xóa đánh giá sao thành công.";
            return RedirectToAction("Details", new { id = rating.ProductID });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int productId, string comment, string? guestName, int? replyToCommentId, IFormFile[]? images)
        {
            if (!ModelState.IsValid)
            {
                TempData["error"] = "Dữ liệu không hợp lệ.";
                return RedirectToAction("Details", new { id = productId });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isVerifiedPurchase = false;

            if (!string.IsNullOrEmpty(userId))
            {
                // Kiểm tra xem người dùng có tồn tại không
                var userExists = await _dataContext.Users.AnyAsync(u => u.Id == userId);
                if (!userExists)
                {
                    TempData["error"] = "Người dùng không hợp lệ.";
                    return RedirectToAction("Index", "Home");
                }
                if (await _dataContext.Orders
                    .AnyAsync(o => o.UserId == userId && o.OrderDetails.Any(od => od.ProductId == productId)))
                {
                    isVerifiedPurchase = true;
                }


            }
            else if (string.IsNullOrEmpty(guestName))
            {
                TempData["error"] = "Vui lòng nhập tên nếu bạn chưa đăng nhập.";
                return RedirectToAction("Details", new { id = productId });
            }

            // Xử lý hình ảnh
            string? imageJson = null;
            if (images != null && images.Length > 0)
            {
                var imageUrls = new List<string>();
                foreach (var image in images)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/media/comments", fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }
                    imageUrls.Add($"/media/comments/{fileName}");
                }
                imageJson = JsonSerializer.Serialize(imageUrls);
            }

            var existingComment = userId != null
                ? await _dataContext.Comments
                    .FirstOrDefaultAsync(c => c.ProductID == productId && c.UserID == userId)
                : null;

            if (existingComment != null)
            {
                // Cập nhật bình luận
                existingComment.Comment = comment;
                existingComment.Images = imageJson;
                existingComment.IsVerifiedPurchase = isVerifiedPurchase;
                existingComment.UpdatedDate = DateTime.Now;
                _dataContext.Comments.Update(existingComment);
                TempData["success"] = "Cập nhật bình luận thành công.";
            }
            else
            {
                // Thêm mới bình luận
                var newComment = new CommentModel
                {
                    ProductID = productId,
                    UserID = userId,
                    GuestName = userId == null ? guestName : null,
                    Comment = comment,
                    IsVerifiedPurchase = isVerifiedPurchase,
                    Images = imageJson,
                    ReplyToCommentID = replyToCommentId,
                    CreatedDate = DateTime.Now
                };
                _dataContext.Comments.Add(newComment);
                TempData["success"] = "Thêm bình luận thành công.";
            }

            await _dataContext.SaveChangesAsync();
            return RedirectToAction("Details", new { id = productId });
        }

        // Xóa bình luận
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteComment(int commentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                TempData["error"] = "Bạn cần đăng nhập để xóa bình luận.";
                return RedirectToAction("Login", "Account");
            }

            var comment = await _dataContext.Comments
                .FirstOrDefaultAsync(c => c.CommentID == commentId);

            if (comment == null)
            {
                TempData["error"] = "Không tìm thấy bình luận.";
                return RedirectToAction("Index", "Home");
            }

            // Kiểm tra quyền xóa: Người dùng sở hữu bình luận hoặc Employee
            var isEmployee = User.IsInRole("Employee");
            if (comment.UserID != userId && !isEmployee)
            {
                TempData["error"] = "Bạn không có quyền xóa bình luận này.";
                return RedirectToAction("Details", new { id = comment.ProductID });
            }

            _dataContext.Comments.Remove(comment);
            await _dataContext.SaveChangesAsync();
            TempData["success"] = "Xóa bình luận thành công.";
            return RedirectToAction("Details", new { id = comment.ProductID });
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0) return RedirectToAction("Index");

            var product = await _dataContext.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.ProductBatteries)
                .Include(p => p.ProductCameras)
                .Include(p => p.ProductPerformances)
                .Include(p => p.ProductSpecialFeatures)
                .Include(p => p.Variants)
                .Include(p => p.Discounts)
                .Include(p => p.ProductImages)
                .Include(p => p.Ratings)
                    .ThenInclude(r => r.User)
                .Include(p => p.Comments)
                    .ThenInclude(c => c.User)
                .Include(p => p.Comments)
                    .ThenInclude(c => c.ReplyToComment)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null)
            {
                TempData["error"] = "Sản phẩm không tồn tại.";
                return RedirectToAction("Index", "Home");
            }

            var relatedProducts = await _dataContext.Products
                .Include(p => p.Discounts) // Include Discounts for related products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Where(p => p.CategoryID == product.CategoryID && p.ProductID != product.ProductID)
                .Take(4)
                .ToListAsync();

            ViewBag.RelatedProducts = relatedProducts;

            // Calculate average rating
            double averageRating = await GetAverageRating(id);
            ViewBag.AverageRating = averageRating;

            var userId = User.Identity.IsAuthenticated ? _userManager.GetUserId(User) : null;
            var history = await _dataContext.ProductViewHistories
                .Where(h => h.UserID == userId)
                .OrderByDescending(h => h.ViewedDate)
                .Include(h => h.Product)
                    .ThenInclude(p => p.Discounts) // Include Discounts for view history products
                .Include(h => h.Product)
                    .ThenInclude(p => p.Brand) // Include Brand
                .Include(h => h.Product)
                    .ThenInclude(p => p.Category) // Include Category
                .ToListAsync();

            ViewBag.HistoryView = history.Select(h => h.Product).Take(5).ToList();
            ViewBag.CartItemCount = HttpContext.Session.GetJson<List<CartItemModel>>("Cart")?.Sum(x => x.Quantity) ?? 0;

            return View(product);
        }

        public async Task<IActionResult> Index()
        {
            var products = await _dataContext.Products.ToListAsync();
            return View(products);
        }




        //public async Task<IActionResult> Details(int Id)
        //{
        //    // Lấy giỏ hàng từ session
        //    List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

        //    // Tính tổng số lượng sản phẩm trong giỏ hàng
        //    int cartItemCount = cartItems.Sum(x => x.Quantity);

        //    // Lưu số lượng sản phẩm trong ViewBag để hiển thị trên giao diện
        //    ViewBag.CartItemCount = cartItemCount;


        //    if (Id <= 0) return RedirectToAction("Index");

        //    var productsById = await _dataContext.Products
        //         .Include(p => p.Brand)  // Bao gồm Brand để có thể hiển thị
        //        .Include(p => p.Category)  // Bao gồm Category để có thể hiển thị
        //        .Include(p => p.Variants)  // Bao gồm cả Variants để nạp biến thể cùng với sản phẩm
        //        .Include(p => p.ProductImages)  // Bao gồm cả ProductImages để nạp hình ảnh cùng với sản phẩm
        //      .Include(p => p.Reviews)  // Bao gồm các bình luận của sản phẩm
        //          .ThenInclude(r => r.User) // Bao gồm User để lấy thông tin người dùng (Email)
        //        .FirstOrDefaultAsync(p => p.ProductID == Id);

        //    if (productsById == null)
        //    {
        //        TempData["error"] = "Sản phẩm không tồn tại.";
        //        return RedirectToAction("Index", "Home");
        //    }

        //    var relatedProducts = await _dataContext.Products
        //        .Where(p => p.CategoryID == productsById.CategoryID && p.ProductID != productsById.ProductID)
        //        .Take(4)
        //        .ToListAsync();

        //    ViewBag.RelatedProducts = relatedProducts;
        //    // Lấy UserId của người dùng đã đăng nhập
        //    var userId = User.Identity.IsAuthenticated
        //        ? _userManager.GetUserId(User)
        //        : null;

        //    // Truy vấn lịch sử sản phẩm đã xem
        //    var history = await _dataContext.ProductViewHistories
        //        .Where(h => h.UserID == userId)
        //        .OrderByDescending(h => h.ViewedDate)
        //        .Include(h => h.Product)
        //        .ToListAsync();

        //    // Lấy danh sách 5 sản phẩm gần nhất
        //    var historyView = history.Select(h => h.Product).Take(Range.All).ToList();

        //    // Gán vào ViewBag
        //    ViewBag.HistoryView = historyView;


        //    return View(productsById);
        //}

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

        //public async Task<IActionResult> DiscountedProducts()
        //{
        //    // Lấy danh sách tất cả các sản phẩm có DiscountPrice khác null và lớn hơn 0
        //    var productsWithDiscount = await _dataContext.Products
        //        .Where(p => p.DiscountPrice.HasValue && p.DiscountPrice.Value > 0)
        //        .ToListAsync();

        //    // Truyền dữ liệu vào ViewBag
        //    ViewBag.BestSellers = productsWithDiscount;

        //    return View();
        //}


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
