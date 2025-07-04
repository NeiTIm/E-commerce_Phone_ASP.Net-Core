using WebBanHang_KhoaLuan.Models.Reponsitory;
using WebBanHang_KhoaLuan.Models;
using Microsoft.EntityFrameworkCore;

namespace WebBanHang_KhoaLuan.Service.Recommendation
{
    public class PersonalizedProductService
    {
        private readonly AppDbContext _context;

        public PersonalizedProductService(AppDbContext context)
        {
            _context = context;
        }
        /*muốn hiện thị danh sách như nào thì thay đổi ở đây*/
        public async Task<List<ProductModel>> GetPersonalizedProducts(string userId)
        {
            var now = DateTime.Now;

            // 1️⃣ Lấy tất cả sản phẩm kèm liên quan
            var allProducts = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Discounts)
                .Include(p => p.ProductViewHistories)
                .Include(p => p.Ratings)
                .ToListAsync();

            // 2️⃣ Các sản phẩm đã xem và đánh giá cao
            var viewedProductIds = allProducts
                .SelectMany(p => p.ProductViewHistories)
                .Where(h => h.UserID == userId)
                .Select(h => h.ProductID)
                .Distinct()
                .ToHashSet();

            var ratedProductIds = allProducts
                .SelectMany(p => p.Ratings)
                .Where(r => r.UserID == userId && r.Rating >= 4)
                .Select(r => r.ProductID)
                .Distinct()
                .ToHashSet();

            // 3️⃣ Danh mục và thương hiệu yêu thích
            var favoriteCategoryIds = allProducts
                .Where(p => viewedProductIds.Contains(p.ProductID) || ratedProductIds.Contains(p.ProductID))
                .Select(p => p.CategoryID)
                .Distinct()
                .ToHashSet();

            var favoriteBrandIds = allProducts
                .Where(p => viewedProductIds.Contains(p.ProductID) || ratedProductIds.Contains(p.ProductID))
                .Select(p => p.BrandID)
                .Distinct()
                .ToHashSet();

            // 4️⃣ Sản phẩm phù hợp sở thích
            var personalizedProducts = allProducts
                .Where(p => favoriteCategoryIds.Contains(p.CategoryID) || favoriteBrandIds.Contains(p.BrandID))
                .OrderByDescending(p =>
                    p.Discounts.Any(d => d.DiscountStartDate <= now &&
                                         (d.DiscountEndDate == null || d.DiscountEndDate >= now)) ? 1 : 0)
                .ThenByDescending(p => p.CreatedDate)
                .ToList();

            var personalizedIds = personalizedProducts.Select(p => p.ProductID).ToHashSet();

            // 5️⃣ Các sản phẩm còn lại
            var additionalProducts = allProducts
                .Where(p => !personalizedIds.Contains(p.ProductID))
                .OrderByDescending(p => p.ProductViewHistories.Sum(h => h.ViewCount))
                .ThenByDescending(p => p.CreatedDate)
                .ToList();

            // 6️⃣ Gộp và trả kết quả
            personalizedProducts.AddRange(additionalProducts);
            return personalizedProducts;
        }



        // ✅ Gợi ý chung cho người dùng chưa đăng nhập
        public async Task<List<ProductModel>> GetGuestRecommendations()
        {
            var now = DateTime.Now;

            // 1️⃣ Lấy danh sách sản phẩm cùng số lượt xem
            var allProducts = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Discounts)
                .Include(p => p.ProductViewHistories)
                .Include(p => p.Ratings)
                .ToListAsync();

            // 2️⃣ Phân loại sản phẩm ưu tiên: có rating trung bình >= 4 hoặc đang giảm giá
            var priorityProducts = allProducts
                .Where(p =>
                    (p.Ratings.Any() && p.Ratings.Average(r => r.Rating) >= 4) ||
                    p.Discounts.Any(d =>
                        d.DiscountStartDate <= now &&
                        (d.DiscountEndDate == null || d.DiscountEndDate >= now)
                    )
                )
                .OrderByDescending(p => p.Ratings.Any() ? p.Ratings.Average(r => r.Rating) : 0)
                .ThenByDescending(p => p.ProductViewHistories.Sum(h => h.ViewCount))
                .ThenByDescending(p => p.CreatedDate)
                .ToList();

            var priorityIds = priorityProducts.Select(p => p.ProductID).ToHashSet();

            // 3️⃣ Lấy các sản phẩm còn lại
            var otherProducts = allProducts
                .Where(p => !priorityIds.Contains(p.ProductID))
                .OrderByDescending(p => p.ProductViewHistories.Sum(h => h.ViewCount))
                .ThenByDescending(p => p.CreatedDate)
                .ToList();

            // 4️⃣ Gộp kết quả
            priorityProducts.AddRange(otherProducts);
            return priorityProducts;
        }



    }

}
