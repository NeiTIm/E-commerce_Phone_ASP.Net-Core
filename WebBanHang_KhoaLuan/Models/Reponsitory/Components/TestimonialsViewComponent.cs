using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebBanHang_KhoaLuan.Models.Reponsitory.Components
{
    public class TestimonialsViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public TestimonialsViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int top = 3)
        {
            var testimonials = await _context.Comments
                .Include(c => c.User)
                .Include(c => c.Product)
                .Where(c => c.IsFeatured && c.ReplyToCommentID == null) // Chỉ lấy bình luận được chọn
                .Select(c => new TestimonialViewModel
                {
                    Comment = c.Comment,
                    GuestName = c.User != null ? c.User.FullName : c.GuestName,
                    Avatar = c.User != null ? c.User.ImageUserProfile : "/images/default-avatar.png",
                    Rating = _context.Ratings
                        .Where(r => r.ProductID == c.ProductID && r.UserID == c.UserID)
                        .Select(r => r.Rating)
                        .FirstOrDefault()
                })
                .OrderByDescending(t => t.Rating)
                .Take(top)
                .ToListAsync();

            return View(testimonials);
        }
        //public async Task<IViewComponentResult> InvokeAsync(int top = 3)
        //{
        //    // Lấy các bình luận mới nhất, có rating từ 4 sao trở lên
        //    var testimonials = await _context.Comments
        //        .Include(c => c.User)
        //        .Include(c => c.Product)
        //        .Where(c => c.ReplyToCommentID == null) // chỉ lấy bình luận gốc
        //        .Where(c => c.UserID != null) // chỉ lấy bình luận của người dùng đã đăng nhập (có UserID)
        //        .OrderByDescending(c => c.CreatedDate)
        //        .Take(top)
        //        .Select(c => new TestimonialViewModel
        //        {
        //            Comment = c.Comment,
        //            GuestName = c.GuestName != null
        //                ? c.GuestName
        //                : (c.User != null ? c.User.FullName : null),
        //            Avatar = (c.User != null && !string.IsNullOrEmpty(c.User.ImageUserProfile))
        //                ? c.User.ImageUserProfile
        //                : "/images/profile-pictures/default-avatar.png",
        //            Rating = _context.Ratings
        //                .Where(r => r.ProductID == c.ProductID && r.UserID == c.UserID && r.Rating >= 4)
        //                .Select(r => r.Rating)
        //                .FirstOrDefault()
        //        })
        //        .Where(t => t.Rating >= 4) // Chỉ lấy những bình luận có rating từ 4 sao trở lên
        //        .ToListAsync();

        //    return View(testimonials);
        //}
    }

    public class TestimonialViewModel
    {
        public string Comment { get; set; }
        public string GuestName { get; set; }
        public string Avatar { get; set; }
        // Property mới để tự động xử lý ảnh mặc định
        public string DisplayAvatar =>
            !string.IsNullOrEmpty(Avatar) ? Avatar : "/images/profile-pictures/default-avatar.png";
        public int Rating { get; set; } // 1 - 5 sao
    }
}
