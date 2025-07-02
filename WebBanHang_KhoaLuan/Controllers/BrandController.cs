using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;
using WebBanHang_KhoaLuan.Models.Repository;

///Test git merge conflict
namespace WebBanHang_KhoaLuan.Controllers
{
    public class BrandController : Controller
    {
        private readonly AppDbContext _dataContext;

        public BrandController(AppDbContext context)
        {
            _dataContext = context;
        }

        private async Task<(List<ProductModel> Products, Paginate Pager, List<SliderModel> Sliders, List<ProductModel> BestSellers/*, List<ProductModel> TopDiscountedProducts*/)> GetPaginatedData(
            IQueryable<ProductModel> query, int pg = 1, int pageSize = 6)
        {
            // Ensure page number is not less than 1
            if (pg < 1)
            {
                pg = 1;
            }

            // Total records
            int recsCount = await query.CountAsync();

            // Create Paginate instance
            var pager = new Paginate(recsCount, pg, pageSize);

            // Calculate records to skip
            int recSkip = (pg - 1) * pageSize;

            // Fetch products with pagination
            var products = await query
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Discounts)
                .Skip(recSkip)
                .Take(pager.PageSize)
                .ToListAsync();

            // Fetch sliders with status == 1
            var sliders = await _dataContext.Sliders.Where(s => s.Status == 1).ToListAsync();

            // Fetch 12 best-selling products
            var bestSellers = await _dataContext.Products
                .Where(p => p.SoldQuantity > 0)
                .OrderByDescending(p => p.SoldQuantity)
                .Take(12)
                .ToListAsync();

            // Fetch top discounted products
            //var allDiscountedProducts = await _dataContext.Products
            //    .Where(p => (p.DiscountPrice.HasValue && p.DiscountPrice.Value > 0 && p.DiscountPrice.Value < p.Price) || !p.DiscountPrice.HasValue)
            //    .Select(p => new
            //    {
            //        Product = p,
            //        DiscountDifference = p.DiscountPrice.HasValue ? p.Price - p.DiscountPrice.Value : 0
            //    })
            //    .OrderByDescending(p => p.DiscountDifference)
            //    .ToListAsync();

            //var topDiscountedProducts = allDiscountedProducts
            //    .Take(12)
            //    .Select(p => p.Product)
            //    .ToList();

            return (products, pager, sliders, bestSellers /*, topDiscountedProducts*/);
        }

        public async Task<IActionResult> Index(int pg = 1, string slug = "", string sort_by = "", string startprice = "", string endprice = "")
        {
            // Lấy giỏ hàng từ session
            List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            // Tính tổng số lượng sản phẩm trong giỏ hàng
            int cartItemCount = cartItems.Sum(x => x.Quantity);

            // Lưu số lượng sản phẩm trong ViewBag để hiển thị trên giao diện
            ViewBag.CartItemCount = cartItemCount;

            // Fetch category by slug
            var category = await _dataContext.Brands
                .FirstOrDefaultAsync(c => c.Slug == slug);
            if (category == null) return RedirectToAction("Index", "Home");

            // Base query for products in this category
            var query = _dataContext.Products
                .Include(p => p.Discounts)
                .Where(p => p.BrandID == category.BrandID)
                .AsQueryable();

            // Apply sorting
            if (!string.IsNullOrEmpty(sort_by))
            {
                switch (sort_by.ToLower())
                {
                    case "price_increase":
                        query = query.OrderBy(p => p.Price);
                        break;
                    case "price_decrease":
                        query = query.OrderByDescending(p => p.Price);
                        break;
                    case "price_newest":
                        query = query.OrderByDescending(p => p.ProductID);
                        break;
                    case "price_oldest":
                        query = query.OrderBy(p => p.ProductID);
                        break;
                    default:
                        query = query.OrderByDescending(p => p.ProductID);
                        break;
                }
            }

            // Apply price filtering
            if (!string.IsNullOrEmpty(startprice) && !string.IsNullOrEmpty(endprice))
            {
                if (decimal.TryParse(startprice, out decimal startPriceValue) && decimal.TryParse(endprice, out decimal endPriceValue))
                {
                    query = query.Where(p => p.Price >= startPriceValue && p.Price <= endPriceValue);
                }
            }

            // Get paginated data
            var (products, pager, sliders, bestSellers/*, topDiscountedProducts*/) = await GetPaginatedData(query, pg);

            // Pass data to view
            ViewBag.Slug = slug;
            ViewBag.SortBy = sort_by;
            ViewBag.StartPrice = startprice;
            ViewBag.EndPrice = endprice;
            ViewBag.Pager = pager;
            ViewBag.Sliders = sliders;
            ViewBag.BestSellers = bestSellers;
            //ViewBag.TopDiscountedProducts = topDiscountedProducts;

            return View(products);
        }



    }
}