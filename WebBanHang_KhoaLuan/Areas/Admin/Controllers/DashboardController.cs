using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Employee")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _dataContext;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IMemoryCache _cache;
        private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(5);

        public DashboardController(AppDbContext context, IWebHostEnvironment webHostEnvironment, IMemoryCache cache)
        {
            _dataContext = context ?? throw new ArgumentNullException(nameof(context));
            _webHostEnvironment = webHostEnvironment ?? throw new ArgumentNullException(nameof(webHostEnvironment));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public class DashboardStatsViewModel
        {
            public int TotalProducts { get; set; }
            public int OutOfStockProducts { get; set; }
            public int LowStockProducts { get; set; }
            public int TotalOrders { get; set; }
            public int TodayOrders { get; set; }
            public int ThisMonthOrders { get; set; }
            public int PendingOrders { get; set; }
            public int CompletedOrders { get; set; }
            public decimal TotalRevenue { get; set; }
            public decimal TodayRevenue { get; set; }
            public decimal ThisMonthRevenue { get; set; }
            public decimal LastMonthRevenue { get; set; }
            public int TotalUsers { get; set; }
            public int NewUsersThisMonth { get; set; }
            public int TotalCategories { get; set; }
            public int TotalBrands { get; set; }
            public int LastMonthOrders { get; set; } // Add this property
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var cacheKey = "DashboardStats";
                if (!_cache.TryGetValue(cacheKey, out DashboardStatsViewModel dashboardStats))
                {
                    var today = DateTime.Today;
                    var thisMonth = new DateTime(today.Year, today.Month, 1);
                    var lastMonth = thisMonth.AddMonths(-1);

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

                    _cache.Set(cacheKey, dashboardStats, _cacheDuration);
                }

                var recentOrders = await _dataContext.Orders
                    .Include(o => o.User)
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

                var monthlyRevenue = await GetMonthlyRevenueAsync();
                var categorySales = await GetCategorySalesAsync();
                var orderStatusDistribution = await GetOrderStatusDistributionAsync();

                ViewBag.DashboardStats = dashboardStats;
                ViewBag.RecentOrders = recentOrders;
                ViewBag.TopProducts = topProducts;
                ViewBag.MonthlyRevenue = monthlyRevenue;
                ViewBag.CategorySales = categorySales;
                ViewBag.OrderStatusDistribution = orderStatusDistribution;

                return View();
            }
            catch (Exception ex)
            {
                // Log exception (implement logging as needed)
                return StatusCode(500, "An error occurred while loading the dashboard.");
            }
        }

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
                // Log exception (implement logging as needed)
                return StatusCode(500, "An error occurred while fetching chart data.");
            }
        }
    }
}