using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using System.Linq;
using System.Threading.Tasks;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Employee")]
    public class FeedbackController : Controller
    {
        private readonly AppDbContext _context;

        public FeedbackController(AppDbContext context)
        {
            _context = context;
        }
        public class AdminFeedbackViewModel
        {
            public List<CommentModel> Comments { get; set; }
            public List<RatingModel> Ratings { get; set; }
        }
        public async Task<IActionResult> Index()
        {
            var comments = await _context.Comments
                .Include(c => c.Product)
                .Include(c => c.User)
                .ToListAsync();

            var ratings = await _context.Ratings
                .Include(r => r.Product)
                .Include(r => r.User)
                .ToListAsync();

            var viewModel = new AdminFeedbackViewModel
            {
                Comments = comments,
                Ratings = ratings
            };

            return View("ManageFeedback", viewModel);
        }

    }
}
