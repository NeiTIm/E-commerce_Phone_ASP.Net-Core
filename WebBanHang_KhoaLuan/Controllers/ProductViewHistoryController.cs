using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;
using WebBanHang_KhoaLuan.Models.ViewModel.ProductViewModel;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class ProductViewHistoryController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUserModel> _userManager;

        public ProductViewHistoryController(AppDbContext context, UserManager<AppUserModel> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        [HttpPost]
        public async Task<IActionResult> AddToViewHistory(int productId)
        {
            // Kiểm tra xem người dùng đã đăng nhập chưa
            string? userId = User.Identity.IsAuthenticated
                             ? _userManager.GetUserId(User)  // Nếu đã đăng nhập, lấy UserID từ Identity
                             : null; 

            // Kiểm tra xem người dùng đã xem sản phẩm này chưa
            var existingHistory = await _context.ProductViewHistories
                .FirstOrDefaultAsync(h => h.UserID == userId && h.ProductID == productId);

            if (existingHistory == null)
            {
                // Nếu chưa có lịch sử, tạo bản ghi mới
                var newHistory = new ProductViewHistoryModel
                {
                    UserID = userId,  // Nếu userId là null, nó sẽ lưu lại với null
                    ProductID = productId,
                    UserName = User.Identity.IsAuthenticated ? _userManager.GetUserName(User) : "Người dùng chưa đăng nhập",  // Lưu tên người dùng nếu đã đăng nhập
                    ViewedDate = DateTime.UtcNow,
                    ViewCount = 1  // Số lần xem là 1
                };

                _context.ProductViewHistories.Add(newHistory);
            }
            else
            {
                // Nếu đã có trong lịch sử, tăng số lần xem lên 1
                existingHistory.ViewCount++;
                existingHistory.ViewedDate = DateTime.UtcNow;  // Cập nhật lại thời gian xem
            }

            await _context.SaveChangesAsync();

           

            return RedirectToAction("Details", "Product", new { id = productId });
        }




        //public async Task<IActionResult> ViewHistory()
        //{
        //    // Lấy UserId của người dùng đã đăng nhập
        //    var userId = User.Identity.IsAuthenticated
        //        ? _userManager.GetUserId(User)  // Lấy UserID nếu người dùng đã đăng nhập
        //        : null;  // Nếu chưa đăng nhập, gán null



        //    // Truy vấn lịch sử sản phẩm đã xem của người dùng
        //    var history = await _context.ProductViewHistories
        //        .Where(h => h.UserID == userId)  // Lọc theo UserID
        //        .OrderByDescending(h => h.ViewedDate)  // Sắp xếp theo ngày xem
        //        .Include(h => h.Product)  // Bao gồm thông tin sản phẩm
        //        .ToListAsync();

        //    // Lấy danh sách sản phẩm từ lịch sử đã xem của người dùng
        //    var historyView = history.Select(h => h.Product).Take(5).ToList(); // Chỉ lấy 5 sản phẩm đã xem gần nhất

        //    // Truyền dữ liệu vào ViewBag
        //    ViewBag.HistoryView = historyView; // Đảm bảo ViewBag.HistoryView là một List<ProductModel>

        //    // Tạo một ViewModel để truyền dữ liệu cho View
        //    var viewModel = new ProductViewHistoryViewModel
        //    {
        //        Product = history.FirstOrDefault()?.Product,  // Lấy thông tin sản phẩm từ lịch sử xem đầu tiên
        //        ViewHistories = history  // Lịch sử xem sản phẩm
        //    };

        //    // Trả về View chính với dữ liệu lịch sử
        //    return View(viewModel);  // Trả về View với ViewModel chứa dữ liệu
        //}
       








    }
}
