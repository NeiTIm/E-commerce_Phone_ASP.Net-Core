using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Repository;
using WebBanHang_KhoaLuan.Models.ViewModel.AccountViewModel;
using WebBanHang_KhoaLuan.Models.ViewModel.ProductViewModel;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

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
        private async Task<(List<ProductModel> Products, Paginate Pager, List<SliderModel> Sliders, List<ProductModel> BestSellers)> GetPaginatedData(
      IQueryable<ProductModel> query, int pg = 1, int pageSize = 6)
        {
            // Đảm bảo số trang không nhỏ hơn 1
            if (pg < 1)
            {
                pg = 1;
            }

            // Tổng số bản ghi
            int recsCount = await query.CountAsync();

            // Tạo Paginate instance
            var pager = new Paginate(recsCount, pg, pageSize);

            // Tính số bản ghi cần bỏ qua
            int recSkip = (pg - 1) * pageSize;

            // Lấy sản phẩm với phân trang
            var products = await query
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Skip(recSkip)
                .Take(pager.PageSize)
                .ToListAsync();

            // Lấy sliders với trạng thái == 1
            var sliders = await _dataContext.Sliders.Where(s => s.Status == 1).ToListAsync();

            // Lấy 12 sản phẩm bán chạy nhất
            var bestSellers = await _dataContext.Products
                .Where(p => p.SoldQuantity > 0)
                .OrderByDescending(p => p.SoldQuantity)
                .Take(12)
                .ToListAsync();

            return (products, pager, sliders, bestSellers);
        }
        //public async Task<IActionResult> Index( int pg = 1)
        //{
        //    var user = await _userManager.GetUserAsync(User);

        //    if (user != null)
        //    {

        //        ViewData["UserName"] = user.UserName;
        //        ViewData["UserEmail"] = user.Email;
        //    }

        //    const int pageSize = 6; // 6 sản phẩm mỗi trang

        //    // Đảm bảo số trang không nhỏ hơn 1
        //    if (pg < 1)
        //    {
        //        pg = 1;
        //    }

        //    // Truy vấn tổng số bản ghi trong cơ sở dữ liệu
        //    int recsCount = _dataContext.Products.Count();

        //    // Tạo một instance mới của Paginate dựa trên tổng số bản ghi và trang hiện tại
        //    var pager = new Paginate(recsCount, pg, pageSize);

        //    // Tính số bản ghi cần bỏ qua
        //    int recSkip = (pg - 1) * pageSize;

        //    // Lấy các sản phẩm cần thiết với phân trang và bao gồm các thực thể liên quan
        //    var data = _dataContext.Products
        //                           .Include(p => p.Category)
        //                           .Include(p => p.Brand)
        //                           .Skip(recSkip)
        //                           .Take(pager.PageSize)
        //                           .ToList();

        //    // Lấy các slider với trạng thái == 1
        //    var sliders = _dataContext.Sliders.Where(s => s.Status == 1).ToList();

        //    // Lấy 5 sản phẩm bán chạy nhất
        //    var bestSellers = _dataContext.Products
        //        .Where(p => p.SoldQuantity > 0)
        //        .OrderByDescending(p => p.SoldQuantity)
        //        .Take(12)// Lấy 10 sản phẩm
        //        .ToList();

        //    ViewBag.BestSellers = bestSellers;


        //    // Truyền pager và sliders đến view qua ViewBag
        //    ViewBag.Pager = pager;
        //    ViewBag.Sliders = sliders;

        //    // Truyền dữ liệu sản phẩm đã phân trang đến view
        //    return View(data);
        //}
        //public async Task<IActionResult> Search(int pg = 1, string searchTerm = "")
        //{
        //    var user = await _userManager.GetUserAsync(User);
        //    if (user != null)
        //    {
        //        ViewData["UserName"] = user.UserName;
        //        ViewData["UserEmail"] = user.Email;
        //    }

        //    const int pageSize = 6; // 6 sản phẩm mỗi trang

        //    // Đảm bảo số trang không nhỏ hơn 1
        //    if (pg < 1)
        //    {
        //        pg = 1;
        //    }

        //    // Truy vấn tổng số bản ghi trong cơ sở dữ liệu với điều kiện tìm kiếm
        //    var query = _dataContext.Products.AsQueryable();

        //    // Tìm kiếm theo tên sản phẩm, danh mục, và thương hiệu
        //    if (!string.IsNullOrEmpty(searchTerm))
        //    {
        //        query = query.Where(p => p.Name.Contains(searchTerm) ||
        //                                 p.Category.Name.Contains(searchTerm) ||   // Tìm kiếm theo tên danh mục
        //                                 p.Brand.Name.Contains(searchTerm));       // Tìm kiếm theo tên thương hiệu
        //    }

        //    int recsCount = query.Count();

        //    // Tạo một instance mới của Paginate dựa trên tổng số bản ghi và trang hiện tại
        //    var pager = new Paginate(recsCount, pg, pageSize);

        //    // Tính số bản ghi cần bỏ qua
        //    int recSkip = (pg - 1) * pageSize;

        //    // Lấy các sản phẩm cần thiết với phân trang và bao gồm các thực thể liên quan
        //    var data = query
        //        .Include(p => p.Category)
        //        .Include(p => p.Brand)
        //        .Skip(recSkip)
        //        .Take(pager.PageSize)
        //        .ToList();

        //    // Lấy các slider với trạng thái == 1
        //    var sliders = _dataContext.Sliders.Where(s => s.Status == 1).ToList();

        //    // Lấy 5 sản phẩm bán chạy nhất
        //    var bestSellers = _dataContext.Products
        //        .Where(p => p.SoldQuantity > 0)
        //        .OrderByDescending(p => p.SoldQuantity)
        //        .Take(12) // Lấy 12 sản phẩm bán chạy
        //        .ToList();

        //    // Truyền thông tin tìm kiếm và các dữ liệu khác vào ViewData
        //    ViewData["SearchTerm"] = searchTerm;
        //    ViewBag.BestSellers = bestSellers;
        //    ViewBag.Pager = pager;
        //    ViewBag.Sliders = sliders;

        //    // Truyền dữ liệu sản phẩm đã phân trang đến view
        //    return View("Search", data); // Đảm bảo trả về view "Search" với dữ liệu tìm kiếm
        //}

        public async Task<IActionResult> Index(int pg = 1, string sort = "")
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                ViewData["UserName"] = user.UserName;
                ViewData["UserEmail"] = user.Email;
            }

            // Truy vấn sản phẩm
            var query = _dataContext.Products.AsQueryable();

            // Áp dụng sắp xếp nếu có
            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort.ToLower())
                {
                    case "price":
                        query = query.OrderBy(p => p.Price);
                        break;
                    case "price-desc":
                        query = query.OrderByDescending(p => p.Price);
                        break;
                    case "name":
                        query = query.OrderBy(p => p.Name);
                        break;
                    default:
                        query = query.OrderBy(p => p.ProductID);
                        break;
                }
            }

            var (products, pager, sliders, bestSellers) = await GetPaginatedData(query, pg);

            // Truyền dữ liệu đến view
            ViewData["Sort"] = sort;
            ViewBag.BestSellers = bestSellers;
            ViewBag.Pager = pager;
            ViewBag.Sliders = sliders;

            return View(products);
        }

        public async Task<IActionResult> Sort(int pg = 1, string sort = "", string priceFilter = "")
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                ViewData["UserName"] = user.UserName;
                ViewData["UserEmail"] = user.Email;
            }

            // Truyền priceFilter vào ViewData để sử dụng trong phân trang
            ViewData["PriceFilter"] = priceFilter;

            var query = _dataContext.Products.AsQueryable();

            // Lọc theo giá
            if (!string.IsNullOrEmpty(priceFilter))
            {
                switch (priceFilter.ToLower())
                {
                    case "under5tr":
                        query = query.Where(p => p.Price < 5000000);
                        break;
                    case "5tr-10tr":
                        query = query.Where(p => p.Price >= 5000000 && p.Price <= 10000000);
                        break;
                    case "above10tr":
                        query = query.Where(p => p.Price > 10000000);
                        break;
                    default:
                        break;
                }
            }

            // Áp dụng sắp xếp nếu có
            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort.ToLower())
                {
                    case "price":
                        query = query.OrderBy(p => p.Price);
                        break;
                    case "price-desc":
                        query = query.OrderByDescending(p => p.Price);
                        break;
                    case "name":
                        query = query.OrderBy(p => p.Name);
                        break;
                    default:
                        query = query.OrderBy(p => p.ProductID);
                        break;
                }
            }

            // Lấy dữ liệu phân trang
            var (products, pager, sliders, bestSellers) = await GetPaginatedData(query, pg);

            // Truyền dữ liệu đến view
            ViewData["Sort"] = sort;
            ViewBag.BestSellers = bestSellers;
            ViewBag.Pager = pager;
            ViewBag.Sliders = sliders;

            return View("Sort", products);
        }

        public async Task<IActionResult> Search(int pg = 1, string searchTerm = "")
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

            // Truy vấn tổng số bản ghi trong cơ sở dữ liệu với điều kiện tìm kiếm
            var query = _dataContext.Products.AsQueryable();

            // Tìm kiếm theo tên sản phẩm, danh mục, và thương hiệu
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = Uri.UnescapeDataString(searchTerm.Trim()).ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(searchTerm) ||
                                         p.Category.Name.ToLower().Contains(searchTerm) ||
                                         p.Brand.Name.ToLower().Contains(searchTerm));
            }

            var (products, pager, sliders, bestSellers) = await GetPaginatedData(query, pg);

            // Truyền dữ liệu đến view
            ViewData["SearchTerm"] = searchTerm; // Đảm bảo giá trị này khớp với tham số đầu vào
            ViewBag.BestSellers = bestSellers;
            ViewBag.Pager = pager;
            ViewBag.Sliders = sliders;

            return View("Search", products);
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
