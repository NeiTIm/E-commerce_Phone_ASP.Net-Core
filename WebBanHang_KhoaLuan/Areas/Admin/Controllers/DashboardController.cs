using Microsoft.AspNetCore.Authorization; // Dùng cho phân quyền truy cập bằng [Authorize]
using Microsoft.AspNetCore.Mvc;           // Cung cấp lớp Controller, IActionResult, View...
using Microsoft.EntityFrameworkCore;      // Làm việc với Entity Framework Core (truy vấn DB)
using Microsoft.Extensions.Caching.Memory;// Sử dụng bộ nhớ đệm (Cache) trong RAM
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebBanHang_KhoaLuan.Models.Reponsitory; // Chứa AppDbContext và các lớp model

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")] // Controller này thuộc khu vực Admin
    [Authorize(Roles = "Admin,Employee")] // Chỉ cho phép role Admin hoặc Employee truy cập
    public class DashboardController : Controller
    {
        // Khai báo các biến dịch vụ dùng trong controller
        private readonly AppDbContext _dataContext; // Làm việc với DB
        private readonly IWebHostEnvironment _webHostEnvironment; // Lấy thông tin môi trường host (wwwroot, path...)
        private readonly IMemoryCache _cache; // Cache dữ liệu trong RAM
        private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(5); // Thời gian lưu cache là 5 phút

        // Constructor nhận các dịch vụ từ Dependency Injection
        public DashboardController(AppDbContext context, IWebHostEnvironment webHostEnvironment, IMemoryCache cache)
        {
            _dataContext = context ?? throw new ArgumentNullException(nameof(context));
            _webHostEnvironment = webHostEnvironment ?? throw new ArgumentNullException(nameof(webHostEnvironment));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        // ViewModel chứa các thống kê của dashboard
        public class DashboardStatsViewModel
        {
            public int TotalProducts { get; set; }         // Tổng số sản phẩm
            public int OutOfStockProducts { get; set; }    // Số sản phẩm hết hàng
            public int LowStockProducts { get; set; }      // Số sản phẩm sắp hết hàng (<=10)
            public int TotalOrders { get; set; }           // Tổng số đơn hàng
            public int TodayOrders { get; set; }           // Đơn hàng hôm nay
            public int ThisMonthOrders { get; set; }       // Đơn hàng trong tháng này
            public int PendingOrders { get; set; }         // Đơn hàng đang chờ xử lý
            public int CompletedOrders { get; set; }       // Đơn hàng đã hoàn tất
            public decimal TotalRevenue { get; set; }      // Tổng doanh thu
            public decimal TodayRevenue { get; set; }      // Doanh thu hôm nay
            public decimal ThisMonthRevenue { get; set; }  // Doanh thu tháng này
            public decimal LastMonthRevenue { get; set; }  // Doanh thu tháng trước
            public int TotalUsers { get; set; }            // Tổng số user
            public int NewUsersThisMonth { get; set; }     // User mới trong tháng
            public int TotalCategories { get; set; }       // Tổng số danh mục
            public int TotalBrands { get; set; }           // Tổng số thương hiệu
            public int LastMonthOrders { get; set; }       // Số đơn tháng trước
        }

        // Action chính hiển thị trang Dashboard
        public async Task<IActionResult> Index()
        {
            try
            {
                var cacheKey = "DashboardStats"; // Key để lưu cache
                if (!_cache.TryGetValue(cacheKey, out DashboardStatsViewModel dashboardStats))
                {
                    // Nếu chưa có cache thì lấy từ DB
                    var today = DateTime.Today; // Ngày hiện tại
                    var thisMonth = new DateTime(today.Year, today.Month, 1); // Ngày đầu tháng này
                    var lastMonth = thisMonth.AddMonths(-1); // Ngày đầu tháng trước

                    dashboardStats = new DashboardStatsViewModel
                    {
                        TotalProducts = await _dataContext.Products.CountAsync(),
                        OutOfStockProducts = await _dataContext.Products.CountAsync(p => p.Quantity <= 0),
                        LowStockProducts = await _dataContext.Products.CountAsync(p => p.Quantity > 0 && p.Quantity <= 10),
                        TotalOrders = await _dataContext.Orders.CountAsync(),
                        TodayOrders = await _dataContext.Orders.CountAsync(o => o.CreatedDate.Date == today),
                        ThisMonthOrders = await _dataContext.Orders.CountAsync(o => o.CreatedDate >= thisMonth),
                        PendingOrders = await _dataContext.Orders.CountAsync(o => o.Status == 1),
                        CompletedOrders = await _dataContext.Orders.CountAsync(o => o.Status == 4),
                        TotalRevenue = await _dataContext.Orders.Where(o => o.Status == 4).SumAsync(o => o.TotalAmount),
                        TodayRevenue = await _dataContext.Orders.Where(o => o.CreatedDate.Date == today && o.Status == 4).SumAsync(o => o.TotalAmount),
                        ThisMonthRevenue = await _dataContext.Orders.Where(o => o.CreatedDate >= thisMonth && o.Status == 4).SumAsync(o => o.TotalAmount),
                        LastMonthRevenue = await _dataContext.Orders.Where(o => o.CreatedDate >= lastMonth && o.CreatedDate < thisMonth && o.Status == 4).SumAsync(o => o.TotalAmount),

                        TotalUsers = await _dataContext.Users.CountAsync(),
                        NewUsersThisMonth = await _dataContext.Users.CountAsync(u => u.CreatedDate >= thisMonth),
                        TotalCategories = await _dataContext.Categories.CountAsync(),
                        TotalBrands = await _dataContext.Brands.CountAsync()
                    };

                    // Lưu vào cache 5 phút
                    _cache.Set(cacheKey, dashboardStats, _cacheDuration);
                }

                // Lấy 10 đơn hàng mới nhất
                var recentOrders = await _dataContext.Orders
                    .Include(o => o.User) // Load user liên quan
                    .OrderByDescending(o => o.CreatedDate)
                    .Take(10)
                    .Select(o => new
                    {
                        o.OrderId,
                        o.OrderCode,
                        CustomerName = o.UserName,
                        o.CreatedDate,
                        o.Status,
                        o.TotalAmount
                    })
                    .ToListAsync();

                // Lấy top 5 sản phẩm bán chạy
                var topProducts = await _dataContext.OrderDetails
                    .Include(od => od.Product)
                    .GroupBy(od => od.ProductId)
                    .Select(g => new
                    {
                        ProductId = g.Key,
                        ProductName = g.First().Product.Name,
                        TotalSold = g.Sum(od => od.Quantity),
                        TotalRevenue = g.Sum(od => od.Quantity * od.Price)
                    })
                    .OrderByDescending(x => x.TotalSold)
                    .Take(5)
                    .ToListAsync();

                // Lấy dữ liệu cho các biểu đồ
                var monthlyRevenue = await GetMonthlyRevenueAsync();
                var categorySales = await GetCategorySalesAsync();
                var orderStatusDistribution = await GetOrderStatusDistributionAsync();

                // Đưa dữ liệu sang View qua ViewBag
                ViewBag.DashboardStats = dashboardStats;
                ViewBag.RecentOrders = recentOrders;
                ViewBag.TopProducts = topProducts;
                ViewBag.MonthlyRevenue = monthlyRevenue;
                ViewBag.CategorySales = categorySales;
                ViewBag.OrderStatusDistribution = orderStatusDistribution;

               

                //
                return View(); // Trả về view Dashboard
            }
            catch (Exception ex)
            {
                // Nếu lỗi thì trả về HTTP 500
                return StatusCode(500, "An error occurred while loading the dashboard.");
            }
        }

        // Lấy doanh thu 12 tháng gần nhất
        private async Task<List<object>> GetMonthlyRevenueAsync()
        {
            var cacheKey = "MonthlyRevenue";
            if (!_cache.TryGetValue(cacheKey, out List<object> monthlyRevenue))
            {
                monthlyRevenue = new List<object>();
                for (int i = 11; i >= 0; i--)
                {
                    var monthStart = DateTime.Today.AddMonths(-i).AddDays(-DateTime.Today.Day + 1);
                    var monthEnd = monthStart.AddMonths(1);

                    var revenue = await _dataContext.Orders
                        .Where(o => o.CreatedDate >= monthStart && o.CreatedDate < monthEnd && o.Status == 4)
                        .SumAsync(o => o.TotalAmount);

                    monthlyRevenue.Add(new
                    {
                        Month = monthStart.ToString("MMM yyyy", new System.Globalization.CultureInfo("vi-VN")),
                        Revenue = revenue
                    });
                }
                _cache.Set(cacheKey, monthlyRevenue, _cacheDuration);
            }
            return monthlyRevenue;
        }

        // Lấy doanh thu theo từng danh mục
        private async Task<List<object>> GetCategorySalesAsync()
        {
            var cacheKey = "CategorySales";
            if (!_cache.TryGetValue(cacheKey, out List<object> categorySales))
            {
                categorySales = await _dataContext.OrderDetails
                    .Include(od => od.Product)
                    .ThenInclude(p => p.Category)
                    .GroupBy(od => od.Product.Category.Name)
                    .Select(g => new
                    {
                        Category = g.Key,
                        Sales = g.Sum(od => od.Quantity * od.Price)
                    })
                    .OrderByDescending(x => x.Sales)
                    .Take(8)
                    .ToListAsync<object>();

                _cache.Set(cacheKey, categorySales, _cacheDuration);
            }
            return categorySales;
        }

        // Lấy phân bổ đơn hàng theo trạng thái
        private async Task<List<object>> GetOrderStatusDistributionAsync()
        {
            var cacheKey = "OrderStatusDistribution";
            if (!_cache.TryGetValue(cacheKey, out List<object> orderStatusDistribution))
            {
                orderStatusDistribution = await _dataContext.Orders
                    .GroupBy(o => o.Status)
                    .Select(g => new
                    {
                        Status = g.Key,
                        Count = g.Count()
                    })
                    .ToListAsync<object>();

                _cache.Set(cacheKey, orderStatusDistribution, _cacheDuration);
            }
            return orderStatusDistribution;
        }

        // API trả dữ liệu doanh thu từng ngày trong tháng hiện tại
        [HttpGet]
        public async Task<IActionResult> GetChartData()
        {
            try
            {
                var today = DateTime.Today;
                var thisMonth = new DateTime(today.Year, today.Month, 1);
                var cacheKey = $"DailySales_{today:yyyyMM}";

                if (!_cache.TryGetValue(cacheKey, out List<object> dailySales))
                {
                    dailySales = new List<object>();
                    for (int i = 0; i < DateTime.DaysInMonth(today.Year, today.Month); i++)
                    {
                        var date = thisMonth.AddDays(i);
                        var sales = await _dataContext.Orders
                            .Where(o => o.CreatedDate.Date == date && o.Status == 4)
                            .SumAsync(o => o.TotalAmount);

                        dailySales.Add(new
                        {
                            Date = date.ToString("dd/MM", new System.Globalization.CultureInfo("vi-VN")),
                            Sales = sales
                        });
                    }
                    _cache.Set(cacheKey, dailySales, _cacheDuration);
                }

                return Json(new { dailySales });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while fetching chart data.");
            }
        }
    }
}
