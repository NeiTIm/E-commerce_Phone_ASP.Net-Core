using WebBanHang_KhoaLuan.Models.Reponsitory;
using WebBanHang_KhoaLuan.Models;
using Microsoft.EntityFrameworkCore;

namespace WebBanHang_KhoaLuan.Service.Recommendation
{
    // Service dùng để gợi ý sản phẩm cá nhân hóa theo người dùng hoặc gợi ý chung cho khách chưa đăng nhập
    public class PersonalizedProductService
    {
        private readonly AppDbContext _context; // DbContext để truy vấn database

        // Constructor nhận DbContext thông qua Dependency Injection
        public PersonalizedProductService(AppDbContext context)
        {
            _context = context;
        }

        /* 
         * Hàm trả về danh sách sản phẩm gợi ý cá nhân hóa cho user theo userId
         *  Muốn thay đổi cách hiển thị danh sách thì chỉnh sửa hàm này
         */
        public async Task<List<ProductModel>> GetPersonalizedProducts(string userId)
        {
            var now = DateTime.Now; // Thời điểm hiện tại để xét điều kiện giảm giá còn hiệu lực

            // 1️ Lấy tất cả sản phẩm cùng các quan hệ liên quan (Brand, Category, Discount, Lịch sử xem, Đánh giá)
            var allProducts = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Discounts)
                .Include(p => p.ProductViewHistories)
                .Include(p => p.Ratings)
                .ToListAsync();

            // 2️ Tập hợp các sản phẩm user đã xem (dựa trên lịch sử xem)
            var viewedProductIds = allProducts
                .SelectMany(p => p.ProductViewHistories)       // Lấy tất cả lịch sử xem của các sản phẩm
                .Where(h => h.UserID == userId)                 // Lọc những lịch sử thuộc user hiện tại
                .Select(h => h.ProductID)                        // Lấy Id sản phẩm đã xem
                .Distinct()
                .ToHashSet();

            // Các sản phẩm user đánh giá cao (rating >= 4)
            var ratedProductIds = allProducts
                .SelectMany(p => p.Ratings)                      // Lấy tất cả đánh giá của các sản phẩm
                .Where(r => r.UserID == userId && r.Rating >= 4)// Lọc đánh giá của user hiện tại với rating >= 4
                .Select(r => r.ProductID)                        // Lấy Id sản phẩm được đánh giá cao
                .Distinct()
                .ToHashSet();

            // 3️ Xác định danh mục và thương hiệu yêu thích dựa trên các sản phẩm đã xem hoặc đánh giá cao
            var favoriteCategoryIds = allProducts
                .Where(p => viewedProductIds.Contains(p.ProductID) || ratedProductIds.Contains(p.ProductID)) // Sản phẩm đã xem hoặc đánh giá cao
                .Select(p => p.CategoryID)                      // Lấy danh mục của các sản phẩm đó
                .Distinct()
                .ToHashSet();

            var favoriteBrandIds = allProducts
                .Where(p => viewedProductIds.Contains(p.ProductID) || ratedProductIds.Contains(p.ProductID)) // Sản phẩm đã xem hoặc đánh giá cao
                .Select(p => p.BrandID)                         // Lấy thương hiệu
                .Distinct()
                .ToHashSet();

            // 4️ Lọc ra sản phẩm phù hợp sở thích (thuộc danh mục hoặc thương hiệu ưa thích)
            var personalizedProducts = allProducts
                .Where(p => favoriteCategoryIds.Contains(p.CategoryID) || favoriteBrandIds.Contains(p.BrandID))
                // Ưu tiên sản phẩm đang có giảm giá (giảm giá đang hiệu lực)
                .OrderByDescending(p =>
                    p.Discounts.Any(d => d.DiscountStartDate <= now &&
                                         (d.DiscountEndDate == null || d.DiscountEndDate >= now)) ? 1 : 0)
                // Nếu cùng giảm giá, ưu tiên sản phẩm mới tạo gần đây
                .ThenByDescending(p => p.CreatedDate)
                .ToList();

            // Tạo danh sách Id các sản phẩm đã chọn để tránh lặp lại
            var personalizedIds = personalizedProducts.Select(p => p.ProductID).ToHashSet();

            // 5️ Lấy các sản phẩm còn lại không thuộc sở thích trên
            var additionalProducts = allProducts
                .Where(p => !personalizedIds.Contains(p.ProductID))
                // Ưu tiên sản phẩm có nhiều lượt xem nhất
                .OrderByDescending(p => p.ProductViewHistories.Sum(h => h.ViewCount))
                // Nếu bằng lượt xem thì ưu tiên sản phẩm mới
                .ThenByDescending(p => p.CreatedDate)
                .ToList();

            // 6️ Gộp 2 danh sách lại (ưu tiên sở thích trước, rồi bổ sung thêm)
            personalizedProducts.AddRange(additionalProducts);

            return personalizedProducts; // Trả về danh sách gợi ý hoàn chỉnh
        }



        //  Gợi ý sản phẩm chung cho khách chưa đăng nhập (khách vãng lai)
        public async Task<List<ProductModel>> GetGuestRecommendations()
        {
            var now = DateTime.Now; // Thời điểm hiện tại

            // 1️⃣ Lấy danh sách sản phẩm cùng các quan hệ liên quan (danh mục, thương hiệu, giảm giá, lịch sử xem, đánh giá)
            var allProducts = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Discounts)
                .Include(p => p.ProductViewHistories)
                .Include(p => p.Ratings)
                .ToListAsync();

            // 2️ Lọc các sản phẩm ưu tiên:
            // - Có rating trung bình >= 4
            // - Hoặc đang trong thời gian giảm giá
            var priorityProducts = allProducts
                .Where(p =>
                    (p.Ratings.Any() && p.Ratings.Average(r => r.Rating) >= 4) ||  // rating trung bình >= 4
                    p.Discounts.Any(d =>
                        d.DiscountStartDate <= now &&
                        (d.DiscountEndDate == null || d.DiscountEndDate >= now)     // đang giảm giá
                    )
                )
                // Sắp xếp ưu tiên theo điểm rating trung bình cao nhất
                .OrderByDescending(p => p.Ratings.Any() ? p.Ratings.Average(r => r.Rating) : 0)
                // Nếu rating bằng nhau thì ưu tiên sản phẩm nhiều lượt xem hơn
                .ThenByDescending(p => p.ProductViewHistories.Sum(h => h.ViewCount))
                // Nếu lượt xem bằng nhau thì ưu tiên sản phẩm mới hơn
                .ThenByDescending(p => p.CreatedDate)
                .ToList();

            var priorityIds = priorityProducts.Select(p => p.ProductID).ToHashSet();

            // 3️ Lấy các sản phẩm còn lại không thuộc danh sách ưu tiên
            var otherProducts = allProducts
                .Where(p => !priorityIds.Contains(p.ProductID))
                .OrderByDescending(p => p.ProductViewHistories.Sum(h => h.ViewCount)) // ưu tiên lượt xem
                .ThenByDescending(p => p.CreatedDate)                                // ưu tiên sản phẩm mới
                .ToList();

            // 4️ Gộp 2 danh sách lại thành kết quả cuối cùng
            priorityProducts.AddRange(otherProducts);

            return priorityProducts; // Trả về danh sách sản phẩm gợi ý cho khách
        }



    }

}
