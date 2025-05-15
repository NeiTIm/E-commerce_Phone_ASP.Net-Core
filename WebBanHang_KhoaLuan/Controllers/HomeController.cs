using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Repository;
using WebBanHang_KhoaLuan.Models.ViewModel.AccountViewModel;
using WebBanHang_KhoaLuan.Models.ViewModel.ProductViewModel;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _dataContext;

        private readonly ILogger<HomeController> _logger;

        private readonly UserManager<AppUserModel> _userManager;
        public HomeController(ILogger<HomeController> logger, AppDbContext context, UserManager<AppUserModel> userManager)
        {
            _logger = logger;
            _dataContext = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index( int pg = 1)
        {
            var user = await _userManager.GetUserAsync(User);
           
            if (user != null)
            {
               
                ViewData["UserName"] = user.UserName;
                ViewData["UserEmail"] = user.Email;
            }
           
            const int pageSize = 6; // 6 sản phẩm mỗi trang

            // Đảm bảo số trang không nhỏ hơn 1
            if (pg < 1)
            {
                pg = 1;
            }

            // Truy vấn tổng số bản ghi trong cơ sở dữ liệu
            int recsCount = _dataContext.Products.Count();

            // Tạo một instance mới của Paginate dựa trên tổng số bản ghi và trang hiện tại
            var pager = new Paginate(recsCount, pg, pageSize);

            // Tính số bản ghi cần bỏ qua
            int recSkip = (pg - 1) * pageSize;

            // Lấy các sản phẩm cần thiết với phân trang và bao gồm các thực thể liên quan
            var data = _dataContext.Products
                                   .Include(p => p.Category)
                                   .Include(p => p.Brand)
                                   .Skip(recSkip)
                                   .Take(pager.PageSize)
                                   .ToList();

            // Lấy các slider với trạng thái == 1
            var sliders = _dataContext.Sliders.Where(s => s.Status == 1).ToList();

            // Lấy 5 sản phẩm bán chạy nhất
            var bestSellers = _dataContext.Products
                .Where(p => p.SoldQuantity > 0)
                .OrderByDescending(p => p.SoldQuantity)
                .Take(12)// Lấy 10 sản phẩm
                .ToList();

            ViewBag.BestSellers = bestSellers;
            

            // Truyền pager và sliders đến view qua ViewBag
            ViewBag.Pager = pager;
            ViewBag.Sliders = sliders;

            // Truyền dữ liệu sản phẩm đã phân trang đến view
            return View(data);
        }




        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
