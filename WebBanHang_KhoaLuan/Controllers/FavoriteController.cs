using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class FavoriteController : Controller
    {
        private readonly UserManager<AppUserModel> _userManager;
        private readonly SignInManager<AppUserModel> _signInManager;
        private readonly AppDbContext _dataContext;

        public FavoriteController(UserManager<AppUserModel> userManager, SignInManager<AppUserModel> signInManager, AppDbContext dataContext)
        {
            // Khởi tạo các dịch vụ cần thiết
            _userManager = userManager;
            _signInManager = signInManager;
            _dataContext = dataContext;
        }
        [HttpPost]
        public IActionResult AddToFavorites(string userId, int productId)
        {
            // Kiểm tra xem sản phẩm đã có trong danh sách yêu thích của người dùng chưa
            var existingFavorite = _dataContext.Favorites
                                               .FirstOrDefault(f => f.UserID == userId && f.ProductID == productId);

            // Nếu sản phẩm đã có trong danh sách yêu thích, trả về thông báo
            if (existingFavorite != null)
            {
                TempData["error"] = "Sản phẩm đã có trong danh sách yêu thích của bạn.";
                // Lấy URL của trang hiện tại
                var referer = Request.Headers["Referer"].ToString();
                return Redirect(referer); // Trả về trang người dùng đang ở
            }

            try
            {
                // Thêm sản phẩm vào danh sách yêu thích
                var favorite = new FavoriteModel
                {
                    UserID = userId,
                    ProductID = productId,
                    CreatedDate = DateTime.Now
                };

                // Thêm vào cơ sở dữ liệu
                _dataContext.Favorites.Add(favorite);
                _dataContext.SaveChanges();

                // Trả về thông báo thành công
                TempData["success"] = "Sản phẩm đã được thêm vào danh sách yêu thích của bạn.";

                // Lấy URL của trang hiện tại và trả về
                var referer = Request.Headers["Referer"].ToString();
                return Redirect(referer); // Trả về trang người dùng đang ở
            }
            catch (Exception ex)
            {
                // Nếu có lỗi, trả về thông báo lỗi
                TempData["error"] = "Có lỗi xảy ra khi thêm sản phẩm vào yêu thích. Vui lòng thử lại.";
                var referer = Request.Headers["Referer"].ToString();
                return Redirect(referer); // Trả về trang người dùng đang ở
            }
        }

        //Xóa sản phẩm khỏi danh sách yêu thích
        [HttpPost]
        public async Task<IActionResult> RemoveFromFavorites(int productId)
        {
            var userId = _userManager.GetUserId(User);

            var favorite = await _dataContext.Favorites
                                              .FirstOrDefaultAsync(f => f.UserID == userId && f.ProductID == productId);

            if (favorite != null)
            {
                _dataContext.Favorites.Remove(favorite);
                await _dataContext.SaveChangesAsync();
            }

            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> ClearFavorites()
        {
            // Lấy thông tin người dùng từ UserManager
            var userId = _userManager.GetUserId(User);

            // Lấy danh sách tất cả các sản phẩm yêu thích của người dùng
            var favorites = await _dataContext.Favorites
                                               .Where(f => f.UserID == userId)
                                               .ToListAsync();

            // Kiểm tra xem người dùng có sản phẩm yêu thích nào không
            if (favorites.Any())
            {
                // Xóa tất cả sản phẩm yêu thích của người dùng
                _dataContext.Favorites.RemoveRange(favorites);
                await _dataContext.SaveChangesAsync(); // Lưu thay đổi vào cơ sở dữ liệu
            }

            // Trả về JSON với success = true
            return Json(new { success = true });
        }


      
        public async Task<IActionResult> UserFavorites()
        {
            // Lấy thông tin người dùng hiện tại (nếu đã đăng nhập)
            var userId = _userManager.GetUserId(User);

            // Lấy danh sách các sản phẩm yêu thích của người dùng
            var favorites = await _dataContext.Favorites
                                              .Where(f => f.UserID == userId)
                                              .ToListAsync();

            var productIds = favorites.Select(f => f.ProductID).ToList();

            var products = await _dataContext.Products
                                              .Where(p => productIds.Contains(p.ProductID))
                                              .ToListAsync();

            return View(products); // Trả về view và truyền dữ liệu sản phẩm vào view
        }

      

    }
}
