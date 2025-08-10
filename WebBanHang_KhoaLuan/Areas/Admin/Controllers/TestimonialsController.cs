using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class TestimonialsController : Controller
    {
        private readonly AppDbContext _context;

        public TestimonialsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var testimonials = await _context.Comments
                .Include(c => c.User)
                .Include(c => c.Product)
                .Where(c => c.ReplyToCommentID == null)
                .Select(c => new CommentWithRatingViewModel
                {
                    CommentID = c.CommentID,
                    CommentText = c.Comment,
                    UserName = c.User != null ? c.User.FullName : c.GuestName,
                    ProductName = c.Product.Name,
                    Rating = _context.Ratings
                        .Where(r => r.ProductID == c.ProductID && r.UserID == c.UserID)
                        .Select(r => r.Rating)
                        .FirstOrDefault(),
                    IsFeatured = c.IsFeatured,
                    ImageUrl = c.User != null ? c.User.ImageUserProfile : null // Truyền null nếu không có ảnh
                })
                .OrderByDescending(x => x.Rating)
                .ToListAsync();

            return View(testimonials);
        }

        // POST: Toggle Featured Status
        [HttpPost]
        public async Task<IActionResult> ToggleFeatured(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null)
            {
                return NotFound();
            }

            comment.IsFeatured = !comment.IsFeatured;
            _context.Update(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public class CommentWithRatingViewModel
        {
            public int CommentID { get; set; }
            public string CommentText { get; set; }
            public string UserName { get; set; }
            public string ProductName { get; set; }
            public string ImageUrl { get; set; } // Thêm trường cho hình ảnh người dùng
                                                 // Property mới để xử lý ảnh mặc định
            public string DisplayImageUrl =>
                !string.IsNullOrEmpty(ImageUrl) ? ImageUrl : "/images/profile-pictures/default-avatar.png";
            public int Rating { get; set; } // Rating từ RatingModel
            public bool IsFeatured { get; set; }
        }
    }
}
