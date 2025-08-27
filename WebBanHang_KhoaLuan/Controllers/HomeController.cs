using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenAI_API.Moderation;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;
using WebBanHang_KhoaLuan.Models.Repository;
using WebBanHang_KhoaLuan.Models.ViewModel.AccountViewModel;
using WebBanHang_KhoaLuan.Models.ViewModel.ProductViewModel;
using WebBanHang_KhoaLuan.Service.Recommendation;
using WebBanHang_KhoaLuan.Service.Users;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class HomeController : Controller
    {
        private readonly PersonalizedProductService _recommendation;
        private readonly AppDbContext _dataContext;

        private readonly ILogger<HomeController> _logger;

        private readonly UserManager<AppUserModel> _userManager;

        public HomeController(ILogger<HomeController> logger, AppDbContext context, UserManager<AppUserModel> userManager, PersonalizedProductService recommendation)
        {
            _logger = logger;
            _dataContext = context;
            _userManager = userManager;
            _recommendation = recommendation;
        }
        private async Task<(List<ProductModel> Products, Paginate Pager, List<SliderModel> Sliders, List<ProductModel> BestSellers, List<ProductModel> TopDiscountedProducts)> GetPaginatedData(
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
            // Lấy tất cả sản phẩm, bao gồm cả những sản phẩm có DiscountPrice null hoặc bằng 0
            var allDiscountedProducts = await _dataContext.Products
              .Include(p => p.Discounts) // Include the Discounts
              .Where(p => p.Discounts.Any(d =>
                  (d.DiscountPrice.HasValue && d.DiscountPrice.Value > p.Price) ||
                  !d.DiscountPrice.HasValue ||
                  d.DiscountPrice.Value != 0))
              .Select(p => new
              {
                  Product = p,
                  DiscountDifference = p.Discounts.Any() ?
                      (p.Discounts.First().DiscountPrice.HasValue ?
                          p.Discounts.First().DiscountPrice.Value - p.Price : 0) : 0
              })
              .OrderByDescending(p => p.DiscountDifference)
              .ToListAsync();

            // Lấy ALL sản phẩm có mức giảm giá lớn nhất
            var topDiscountedProducts = allDiscountedProducts
                .Take(Range.All) 
                .Select(p => p.Product) // Lấy lại thông tin sản phẩm
                .ToList();




            return (products, pager, sliders, bestSellers, topDiscountedProducts);
        }
  
        public async Task<IActionResult> Index(
         int pg = 1,
         int recommendationPage = 1,
         int recommendationPageSize = 6,
         List<int> BrandIDs = null,
         List<int> CategoryIDs = null,
         int? MinPrice = null,
         int? MaxPrice = null,
         bool? OnlyInStock = null
        )
        {
            var cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
            ViewBag.CartItemCount = cartItems.Sum(x => x.Quantity);

            var user = await _userManager.GetUserAsync(User);
            List<ProductModel> personalizedProducts;
            int totalRecommendationCount = 0;

            if (user != null)
            {
                ViewData["UserName"] = user.UserName;
                ViewData["UserEmail"] = user.Email;

                ViewBag.SearchSuggestions = await GetSearchSuggestions(user);
                var allPersonalized = await _recommendation.GetPersonalizedProducts(user.Id);
                totalRecommendationCount = allPersonalized.Count;

                personalizedProducts = allPersonalized
                    .Skip((recommendationPage - 1) * recommendationPageSize)
                    .Take(recommendationPageSize)
                    .ToList();
            }
            else
            {
                var guestRecommendations = await _recommendation.GetGuestRecommendations();
                totalRecommendationCount = guestRecommendations.Count;

                personalizedProducts = guestRecommendations
                    .Skip((recommendationPage - 1) * recommendationPageSize)
                    .Take(recommendationPageSize)
                    .ToList();
            }

            ViewBag.PersonalizedProducts = personalizedProducts;
            ViewBag.RecommendationPager = new Paginate(totalRecommendationCount, recommendationPage, recommendationPageSize);

            // ✅ Xác định đã lọc chưa
            bool isFiltered = (BrandIDs != null && BrandIDs.Any())
                           || (CategoryIDs != null && CategoryIDs.Any())
                           || MinPrice.HasValue
                           || MaxPrice.HasValue
                           || OnlyInStock == true;
            ViewBag.IsFiltered = isFiltered;

            // Query ban đầu
            var query = _dataContext.Products
                .Include(p => p.Discounts)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .AsQueryable();

            // Nếu có lọc => áp dụng lọc
            if (isFiltered)
            {
                if (BrandIDs != null && BrandIDs.Any())
                    query = query.Where(p => BrandIDs.Contains(p.BrandID));

                if (CategoryIDs != null && CategoryIDs.Any())
                    query = query.Where(p => CategoryIDs.Contains(p.CategoryID));

                if (MinPrice.HasValue)
                    query = query.Where(p => p.Price >= MinPrice.Value);

                if (MaxPrice.HasValue)
                    query = query.Where(p => p.Price <= MaxPrice.Value);

                if (OnlyInStock == true)
                    query = query.Where(p => p.Quantity > 0);
            }

            // Trả về data
            var (products, pager, sliders, bestSellers, topDiscountedProducts) = await GetPaginatedData(query, pg);

            ViewBag.BestSellers = bestSellers;
            ViewBag.Pager = pager;
            ViewBag.Sliders = sliders;
            ViewBag.TopDiscountedProducts = topDiscountedProducts;
            ViewBag.Brands = _dataContext.Brands.ToList();
            ViewBag.Categories = _dataContext.Categories.ToList();

            return View(products);
        }

        public async Task<IActionResult> Filter(ProductFilterViewModel filter, int pg = 1, List<int> BrandIDs = null,
         List<int> CategoryIDs = null,
         int? MinPrice = null,
         int? MaxPrice = null,
         bool? OnlyInStock = null)
        {
            // 👉 Lấy dữ liệu giỏ hàng
            var cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
            ViewBag.CartItemCount = cartItems.Sum(x => x.Quantity);
            // ✅ Xác định đã lọc chưa
            bool isFiltered = (BrandIDs != null && BrandIDs.Any())
            || (CategoryIDs != null && CategoryIDs.Any())
                           || MinPrice.HasValue
                           || MaxPrice.HasValue
                           || OnlyInStock == true;
            ViewBag.IsFiltered = isFiltered;
            // 👉 Truy vấn sản phẩm theo bộ lọc
            var query = _dataContext.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Discounts)
                .AsQueryable();

            // 👉 Áp dụng điều kiện lọc
            if (filter.BrandIDs != null && filter.BrandIDs.Any())
                query = query.Where(p => filter.BrandIDs.Contains(p.BrandID));

            if (filter.CategoryIDs != null && filter.CategoryIDs.Any())
                query = query.Where(p => filter.CategoryIDs.Contains(p.CategoryID));

            if (filter.MinPrice.HasValue)
                query = query.Where(p => p.Price >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);

            if (filter.OnlyInStock == true)
                query = query.Where(p => p.Quantity > 0);

            

            // 👉 Phân trang và lấy dữ liệu slider, bestseller, discounted
            var (products, pager, sliders, bestSellers, topDiscountedProducts) = await GetPaginatedData(query, pg);

            // 👉 Truyền các dữ liệu phụ cần thiết cho view
        
            ViewBag.Pager = pager;
            ViewBag.Filter = filter;
            ViewBag.Sliders = sliders;
            ViewBag.BestSellers = bestSellers;
            ViewBag.TopDiscountedProducts = topDiscountedProducts;
            ViewBag.Brands = _dataContext.Brands.ToList();
            ViewBag.Categories = _dataContext.Categories.ToList();

            return View("Index", products);
        }




        public async Task<IActionResult> VoucherProducts(int pg = 1)
        {
            var currentDate = DateTime.Now;

            // Lấy giỏ hàng từ session
            List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
            int cartItemCount = cartItems.Sum(x => x.Quantity);
            ViewBag.CartItemCount = cartItemCount;

            // Thông tin người dùng
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                ViewData["UserName"] = user.UserName;
                ViewData["UserEmail"] = user.Email;
            }

            // Truy vấn các sản phẩm đang áp dụng voucher
            var query = _dataContext.VoucherProducts
                .Include(vp => vp.Product).ThenInclude(p => p.Category)
                .Include(vp => vp.Product).ThenInclude(p => p.Brand)
                .Include(vp => vp.Product).ThenInclude(p => p.Discounts)
                .Include(vp => vp.Voucher)
                .Where(vp => vp.Voucher.StartDate <= currentDate &&
                             (vp.Voucher.EndDate == null || vp.Voucher.EndDate >= currentDate))
                .Select(vp => vp.Product)
                .Distinct()
                .OrderBy(p => p.Name)
                .AsQueryable();

            // Gọi phân trang và các dữ liệu liên quan
            var (products, pager, sliders, bestSellers, topDiscountedProducts) = await GetPaginatedData(query, pg);

            ViewBag.BestSellers = bestSellers;
            ViewBag.Pager = pager;
            ViewBag.Sliders = sliders;
            ViewBag.TopDiscountedProducts = topDiscountedProducts;

            return View("VoucherProducts", products); // Dùng chung view Sort.cshtml
        }


        public async Task<IActionResult> NewProducts(int pg = 1)
        {
            // Lấy giỏ hàng từ session
            List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
            int cartItemCount = cartItems.Sum(x => x.Quantity);
            ViewBag.CartItemCount = cartItemCount;

            // Thông tin người dùng
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                ViewData["UserName"] = user.UserName;
                ViewData["UserEmail"] = user.Email;
            }

            // Truy vấn sản phẩm mới (tạo gần đây nhất)
            var query = _dataContext.Products
                .Include(p => p.Discounts)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Ratings) 
                .OrderByDescending(p => p.CreatedDate) // sản phẩm mới nhất trước
                .AsQueryable();

            // Gọi hàm phân trang và lấy các dữ liệu phụ
            var (products, pager, sliders, bestSellers, topDiscountedProducts) = await GetPaginatedData(query, pg);

            // Truyền dữ liệu sang View
            ViewBag.BestSellers = bestSellers;
            ViewBag.Pager = pager;
            ViewBag.Sliders = sliders;
            ViewBag.TopDiscountedProducts = topDiscountedProducts;

            return View("NewProducts", products); 
        }

        public async Task<IActionResult> Discounted(int pg = 1)
        {
            // Lấy giỏ hàng từ session
            List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
            int cartItemCount = cartItems.Sum(x => x.Quantity);
            ViewBag.CartItemCount = cartItemCount;

            // Thông tin user
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                ViewData["UserName"] = user.UserName;
                ViewData["UserEmail"] = user.Email;
            }

            // Truy vấn sản phẩm có giảm giá
            var query = _dataContext.Products
                .Include(p => p.Discounts)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Where(p => p.Discounts.Any(d =>
                    d.DiscountStartDate <= DateTime.Now &&
                    (d.DiscountEndDate == null || d.DiscountEndDate >= DateTime.Now)))
                .AsQueryable();

            // Phân trang và lấy các dữ liệu phụ
            var (products, pager, sliders, bestSellers, topDiscountedProducts) = await GetPaginatedData(query, pg);

            // Truyền dữ liệu sang View
            ViewBag.BestSellers = bestSellers;
            ViewBag.Pager = pager;
            ViewBag.Sliders = sliders;
            ViewBag.TopDiscountedProducts = topDiscountedProducts;

            return View("Discounted", products); 
        }


        public async Task<IActionResult> Sort(int pg = 1, string sort = "", string priceFilter = "")
        {
            // Lấy giỏ hàng từ session
            List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            // Tính tổng số lượng sản phẩm trong giỏ hàng
            int cartItemCount = cartItems.Sum(x => x.Quantity);

            // Lưu số lượng sản phẩm trong ViewBag để hiển thị trên giao diện
            ViewBag.CartItemCount = cartItemCount;
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                ViewData["UserName"] = user.UserName;
                ViewData["UserEmail"] = user.Email;
            }

            // Truyền priceFilter vào ViewData để sử dụng trong phân trang
            ViewData["PriceFilter"] = priceFilter;

            // Truy vấn sản phẩm và bao gồm bảng Discounts
            var query = _dataContext.Products
                .Include(p => p.Discounts) // Bao gồm bảng Discounts
                .Include(p => p.Category)  // Bao gồm Category nếu cần
                .Include(p => p.Brand)     // Bao gồm Brand nếu cần
                .AsQueryable();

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

            var (products, pager, sliders, bestSellers, topDiscountedProducts) = await GetPaginatedData(query, pg);

            // Truyền dữ liệu đến view
            ViewData["Sort"] = sort;
            ViewBag.BestSellers = bestSellers;
            ViewBag.Pager = pager;
            ViewBag.Sliders = sliders;
            ViewBag.TopDiscountedProducts = topDiscountedProducts;

            return View("Sort", products);
        }



        public async Task<IActionResult> Search(int pg = 1, string searchTerm = "")
        {
            // Lấy giỏ hàng từ session
            List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            // Tính tổng số lượng sản phẩm trong giỏ hàng
            int cartItemCount = cartItems.Sum(x => x.Quantity);

            // Lưu số lượng sản phẩm trong ViewBag để hiển thị trên giao diện
            ViewBag.CartItemCount = cartItemCount;


            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                ViewData["UserName"] = user.UserName;
                ViewData["UserEmail"] = user.Email;

                // Lưu lịch sử tìm kiếm
                await RecordSearchHistory(user, searchTerm);

                // Lấy gợi ý tìm kiếm cá nhân hóa
                var searchSuggestions = await GetSearchSuggestions(user);
                ViewBag.SearchSuggestions = searchSuggestions;
            }

            const int pageSize = 6; // 6 sản phẩm mỗi trang

            // Đảm bảo số trang không nhỏ hơn 1
            if (pg < 1)
            {
                pg = 1;
            }

            // Truy vấn tổng số bản ghi trong cơ sở dữ liệu với điều kiện tìm kiếm
            // Truy vấn sản phẩm và bao gồm bảng Discounts
            var query = _dataContext.Products
                .Include(p => p.Discounts) // Bao gồm bảng Discounts
                .Include(p => p.Category)  // Bao gồm Category nếu cần
                .Include(p => p.Brand)     // Bao gồm Brand nếu cần
                .AsQueryable();

            // Tìm kiếm theo tên sản phẩm, danh mục, và thương hiệu
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = Uri.UnescapeDataString(searchTerm.Trim()).ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(searchTerm) ||
                                          p.Category.Name.ToLower().Contains(searchTerm) ||
                                          p.Brand.Name.ToLower().Contains(searchTerm));
            }

            var (products, pager, sliders, bestSellers, topDiscountedProducts) = await GetPaginatedData(query, pg);

            // Truyền dữ liệu đến view
            ViewData["SearchTerm"] = searchTerm; // Đảm bảo giá trị này khớp với tham số đầu vào
            ViewBag.BestSellers = bestSellers;
            ViewBag.Pager = pager;
            ViewBag.Sliders = sliders;
            //ViewBag.TopDiscountedProducts = topDiscountedProducts;
            return View("Search", products);
        }
        private async Task RecordSearchHistory(IdentityUser user, string searchTerm)
        {
            if (user == null || string.IsNullOrEmpty(searchTerm))
            {
                return;
            }

            var deviceInfo = "Web Browser"; // Bạn có thể lấy thông tin thiết bị từ request headers hoặc cookies
            var searchResultsCount = await _dataContext.Products
                .Where(p => p.Name.ToLower().Contains(searchTerm.ToLower()) ||
                           p.Category.Name.ToLower().Contains(searchTerm.ToLower()) ||
                           p.Brand.Name.ToLower().Contains(searchTerm.ToLower()))
                .CountAsync();

            var location = "Hồ Chí Minh"; // Ví dụ, lấy vị trí người dùng từ IP hoặc dịch vụ khác

            // Kiểm tra xem đã có tìm kiếm nào với UserId và SearchQuery giống nhau chưa
            var existingSearchHistory = await _dataContext.SearchHistories
                .Where(sh => sh.UserId == user.Id && sh.SearchQuery == searchTerm)
                .OrderByDescending(sh => sh.SearchDate) // Sắp xếp theo SearchDate từ mới đến cũ
                .ToListAsync();

            // Nếu đã có 3 lịch sử tìm kiếm, xóa mục cũ nhất (là mục cuối cùng trong danh sách)
            if (existingSearchHistory.Count >= 3)
            {
                var oldestSearch = existingSearchHistory.Last(); // Mục cũ nhất là phần tử cuối cùng
                _dataContext.SearchHistories.Remove(oldestSearch);
            }

            // Lưu thông tin lịch sử tìm kiếm mới
            var searchHistory = new SearchHistoryModel
            {
                UserId = user.Id,
                SearchQuery = searchTerm,
                SearchDate = DateTime.UtcNow,
                DeviceInfo = deviceInfo,
                SearchResultsCount = searchResultsCount,
                Location = location
            };

            // Thêm vào cơ sở dữ liệu
            _dataContext.SearchHistories.Add(searchHistory);
            await _dataContext.SaveChangesAsync();
        }

        private async Task<List<string>> GetSearchSuggestions(IdentityUser user)
        {
            var searchHistory = await _dataContext.SearchHistories
                .Where(sh => sh.UserId == user.Id)
                .OrderByDescending(sh => sh.SearchDate)  // Sắp xếp theo thời gian tạo (tìm kiếm gần nhất lên đầu)
                .Select(sh => sh.SearchQuery)
                .ToListAsync();

            if (searchHistory == null || !searchHistory.Any())
            {
                return new List<string>();
            }

            var suggestions = searchHistory
                .Where(sh => !string.IsNullOrEmpty(sh))
                .Distinct()
                .Take(Range.All)
                .ToList();

            return suggestions;
        }

        [HttpPost]
        public async Task<IActionResult> ClearSearchHistory()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                // Xóa tất cả lịch sử tìm kiếm của người dùng
                var searchHistory = await _dataContext.SearchHistories
                    .Where(sh => sh.UserId == user.Id)
                    .ToListAsync();

                _dataContext.SearchHistories.RemoveRange(searchHistory);
                await _dataContext.SaveChangesAsync();
            }

            // Trả về phản hồi thành công
            return RedirectToAction("Index", "Home"); // Hoặc trả về một view khác nếu cần
        }

        public ActionResult GetRecommendedProducts()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            const int recommendationCount = 5;
            List<ProductModel> recommendations;

            // Nếu chưa đăng nhập → trả về sản phẩm rating cao (>= 4 sao) + bán chạy
            if (string.IsNullOrEmpty(userId))
            {
                recommendations = _dataContext.Products
                    .Include(p => p.Ratings)
                    .Include(p => p.Discounts)
                    .Include(p => p.ProductViewHistories)
                    .Where(p => p.Ratings.Average(r => r.Rating) >= 4.0) // Chỉ lấy từ 4 sao trở lên
                    .OrderByDescending(p => p.Ratings.Average(r => r.Rating))
                    .ThenByDescending(p => p.SoldQuantity ?? 0)
                    .Take(recommendationCount)
                    .ToList();
                
            }
            else
            {
                // Lấy sản phẩm xem gần nhất từ lịch sử
                var lastViewed = _dataContext.ProductViewHistories
                    .Where(h => h.UserID == userId)
                    .OrderByDescending(h => h.ViewedDate)
                    .Include(h => h.Product)
                        .ThenInclude(p => p.Ratings)
                    .Select(h => h.Product)
                    .FirstOrDefault();

                if (lastViewed == null)
                {
                    // Chưa có lịch sử xem → trả về sản phẩm rating cao (>= 4 sao) + bán chạy
                    recommendations = _dataContext.Products
                        .Include(p => p.Ratings)
                        .Include(p => p.Discounts)
                        .Include(p => p.ProductViewHistories)
                        .Where(p => p.Ratings.Average(r => r.Rating) >= 4.0) // Chỉ lấy từ 4 sao trở lên
                        .OrderByDescending(p => p.Ratings.Average(r => r.Rating))
                        .ThenByDescending(p => p.SoldQuantity ?? 0)
                        .Take(recommendationCount)
                        .ToList();
                }
                else
                {
                    // Ưu tiên 1: Sản phẩm cùng thương hiệu + rating cao (>= 4 sao)
                    var sameBrandProducts = _dataContext.Products
                        .Include(p => p.Ratings)
                        .Include(p => p.Discounts)
                        .Include(p => p.ProductViewHistories)
                        .Where(p => p.BrandID == lastViewed.BrandID &&
                                   p.ProductID != lastViewed.ProductID &&
                                   p.Ratings.Average(r => r.Rating) >= 4.0) // Chỉ lấy từ 4 sao trở lên
                        .OrderByDescending(p => p.Ratings.Average(r => r.Rating))
                        .ThenByDescending(p => p.SoldQuantity ?? 0)
                        .Take(recommendationCount)
                        .ToList();

                    recommendations = sameBrandProducts;

                    // Nếu chưa đủ, ưu tiên 2: Sản phẩm rating cao toàn hệ thống (>= 4 sao)
                    if (recommendations.Count < recommendationCount)
                    {
                        var excludedIds = recommendations.Select(r => r.ProductID)
                            .Append(lastViewed.ProductID)
                            .Distinct()
                            .ToList();

                        var highRatedProducts = _dataContext.Products
                            .Include(p => p.Ratings)
                            .Include(p => p.Discounts)
                            .Include(p => p.ProductViewHistories)
                            .Where(p => !excludedIds.Contains(p.ProductID) &&
                                       p.Ratings.Average(r => r.Rating) >= 4.0) // Chỉ lấy từ 4 sao trở lên
                            .OrderByDescending(p => p.Ratings.Average(r => r.Rating))
                            .ThenByDescending(p => p.SoldQuantity ?? 0)
                            .Take(recommendationCount - recommendations.Count)
                            .ToList();

                        recommendations.AddRange(highRatedProducts);
                    }

                    // Nếu vẫn chưa đủ (rất hiếm), ưu tiên 3: Sản phẩm bán chạy nhất (>= 3.5 sao)
                    if (recommendations.Count < recommendationCount)
                    {
                        var remainingIds = recommendations.Select(r => r.ProductID)
                            .Append(lastViewed.ProductID)
                            .Distinct()
                            .ToList();

                        var bestSellingProducts = _dataContext.Products
                            .Include(p => p.Ratings)
                            .Include(p => p.Discounts)
                            .Include(p => p.ProductViewHistories)
                            .Where(p => !remainingIds.Contains(p.ProductID) &&
                                       p.Ratings.Average(r => r.Rating) >= 3.5) // Ít nhất 3.5 sao
                            .OrderByDescending(p => p.SoldQuantity ?? 0)
                            .ThenByDescending(p => p.Ratings.Average(r => r.Rating))
                            .Take(recommendationCount - recommendations.Count)
                            .ToList();

                        recommendations.AddRange(bestSellingProducts);
                    }

                    // Nếu cực kỳ hiếm vẫn chưa đủ, lấy sản phẩm tốt nhất có thể
                    if (recommendations.Count < recommendationCount)
                    {
                        var finalIds = recommendations.Select(r => r.ProductID)
                            .Append(lastViewed.ProductID)
                            .Distinct()
                            .ToList();

                        var fallbackProducts = _dataContext.Products
                            .Include(p => p.Ratings)
                            .Include(p => p.Discounts)
                            .Include(p => p.ProductViewHistories)
                            .Where(p => !finalIds.Contains(p.ProductID))
                            .OrderByDescending(p => p.Ratings.Average(r => r.Rating))
                            .ThenByDescending(p => p.SoldQuantity ?? 0)
                            .Take(recommendationCount - recommendations.Count)
                            .ToList();

                        recommendations.AddRange(fallbackProducts);
                    }
                }
            }
            //  Tính tổng lượt xem cho tất cả sản phẩm trong danh sách
            foreach (var p in recommendations)
            {
                p.ViewCount = p.ProductViewHistories?.Sum(v => v.ViewCount) ?? 0;
            }
            return PartialView("_RecommendedProductsPartial", recommendations);
        }


        public IActionResult Privacy()
        {
            return View();
        }
        public async Task<IActionResult> Contact()
        {
            // Giả sử chỉ có 1 bản ghi thông tin công ty
            var info = await _dataContext.FooterInfos.FirstOrDefaultAsync();
            return View(info);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


    }
}
