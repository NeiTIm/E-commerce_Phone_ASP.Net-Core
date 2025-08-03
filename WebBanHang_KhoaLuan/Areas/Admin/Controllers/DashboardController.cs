using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using WebBanHang_KhoaLuan.Models.Reponsitory;
using System.Linq;

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Employee")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _dataContext;
        private readonly IWebHostEnvironment _webHostEnvironment;
        
        public DashboardController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _dataContext = context;
            _webHostEnvironment = webHostEnvironment;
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
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var thisMonth = DateTime.Today.AddDays(-DateTime.Today.Day + 1);
            var lastMonth = thisMonth.AddMonths(-1);

            // Dashboard Statistics
            var dashboardStats = new DashboardStatsViewModel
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
                //NewUsersThisMonth = await _dataContext.Users.CountAsync(u => u.CreatedAt >= thisMonth),

                TotalCategories = await _dataContext.Categories.CountAsync(),
                TotalBrands = await _dataContext.Brands.CountAsync()
            };


            // Recent Orders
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

            // Top Selling Products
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

            // Monthly Revenue Data (Last 12 months)
            var monthlyRevenue = new List<object>();
            for (int i = 11; i >= 0; i--)
            {
                var monthStart = DateTime.Today.AddMonths(-i).AddDays(-DateTime.Today.Day + 1);
                var monthEnd = monthStart.AddMonths(1);
                
                var revenue = await _dataContext.Orders
                    .Where(o => o.CreatedDate >= monthStart && o.CreatedDate < monthEnd && o.Status == 4)
                    .SumAsync(o => o.TotalAmount);
                
                monthlyRevenue.Add(new
                {
                    Month = monthStart.ToString("MMM yyyy"),
                    Revenue = revenue
                });
            }

            // Category Sales Data
            var categorySales = await _dataContext.OrderDetails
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
                .ToListAsync();

            // Order Status Distribution
            var orderStatusDistribution = await _dataContext.Orders
                .GroupBy(o => o.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            ViewBag.DashboardStats = dashboardStats;
            ViewBag.RecentOrders = recentOrders;
            ViewBag.TopProducts = topProducts;
            ViewBag.MonthlyRevenue = monthlyRevenue;
            ViewBag.CategorySales = categorySales;
            ViewBag.OrderStatusDistribution = orderStatusDistribution;
            
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetChartData()
        {
            var today = DateTime.Today;
            var thisMonth = DateTime.Today.AddDays(-DateTime.Today.Day + 1);

            // Daily sales for current month
            var dailySales = new List<object>();
            for (int i = 0; i < DateTime.DaysInMonth(today.Year, today.Month); i++)
            {
                var date = thisMonth.AddDays(i);
                var sales = await _dataContext.Orders
                    .Where(o => o.CreatedDate.Date == date && o.Status == 4)
                    .SumAsync(o => o.TotalAmount);
                
                dailySales.Add(new
                {
                    Date = date.ToString("dd/MM"),
                    Sales = sales
                });
            }

            return Json(new { dailySales });
        }
    }
}