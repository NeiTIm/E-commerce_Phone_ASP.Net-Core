using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;
using WebBanHang_KhoaLuan.Models.ViewModel.ProductViewModel;
using Microsoft.AspNetCore.Http;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class ProductViewHistoryController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUserModel> _userManager;
        private const string SessionKey = "AnonymousUserId";

        public ProductViewHistoryController(AppDbContext context, UserManager<AppUserModel> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private string GetOrCreateAnonymousUserId()
        {
            var anonymousUserId = HttpContext.Session.GetString(SessionKey);

            if (string.IsNullOrEmpty(anonymousUserId))
            {
                anonymousUserId = Guid.NewGuid().ToString();
                HttpContext.Session.SetString(SessionKey, anonymousUserId);
            }

            return anonymousUserId;
        }

        [HttpPost]
        public async Task<IActionResult> AddToViewHistory(int productId)
        {
            string? userId = null;
            string? guestId = null;
            string? userName = null;

            if (User.Identity.IsAuthenticated)
            {
                userId = _userManager.GetUserId(User);
                userName = _userManager.GetUserName(User);
            }
            else
            {
                if (string.IsNullOrEmpty(HttpContext.Session.GetString("GuestID")))
                {
                    HttpContext.Session.SetString("GuestID", Guid.NewGuid().ToString());
                }
                guestId = HttpContext.Session.GetString("GuestID");
                userName = "Khách vãng lai";
            }

            // Tìm history theo UserID hoặc GuestID
            var existingHistory = await _context.ProductViewHistories
                .FirstOrDefaultAsync(h =>
                    h.ProductID == productId &&
                    ((userId != null && h.UserID == userId) ||
                     (guestId != null && h.GuestID == guestId)));

            if (existingHistory == null)
            {
                var newHistory = new ProductViewHistoryModel
                {
                    UserID = userId,
                    GuestID = guestId,
                    UserName = userName,
                    ProductID = productId,
                    ViewedDate = DateTime.UtcNow,
                    ViewCount = 1
                };

                _context.ProductViewHistories.Add(newHistory);
            }
            else
            {
                existingHistory.ViewCount++;
                existingHistory.ViewedDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Product", new { id = productId });
        }


        public ActionResult GetRecentlyViewed()
        {
            string? userId = User.Identity.IsAuthenticated
                ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                : null;

            string? guestId = HttpContext.Session.GetString("GuestID");

            // Nếu không có gì thì return rỗng
            if (string.IsNullOrEmpty(userId) && string.IsNullOrEmpty(guestId))
            {
                return PartialView("_RecentlyViewedPartial", new List<ProductModel>());
            }

            var recentlyViewed = _context.ProductViewHistories
                .Include(h => h.Product)
                    .ThenInclude(p => p.Discounts)
                .Where(h =>
                    (!string.IsNullOrEmpty(userId) && h.UserID == userId) ||
                    (!string.IsNullOrEmpty(guestId) && h.GuestID == guestId)
                )
                .OrderByDescending(h => h.ViewedDate)
                .Take(5)
                .Select(h => h.Product)
                .ToList();

            return PartialView("_RecentlyViewedPartial", recentlyViewed);
        }




        public async Task<IActionResult> Index()
        {
            string userId;

            if (User.Identity.IsAuthenticated)
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            }
            else
            {
                userId = "anonymous_" + HttpContext.Session.GetString(SessionKey);
            }

            if (string.IsNullOrEmpty(userId))
            {
                return View(new List<ProductViewHistoryModel>());
            }

            var histories = await _context.ProductViewHistories
                .Where(h => h.UserID == userId)
                .OrderByDescending(h => h.ViewedDate)
                .Include(h => h.Product)
                .ToListAsync();

            return View(histories);
        }

        [HttpPost]
        public async Task<IActionResult> ClearHistory()
        {
            string userId;

            if (User.Identity.IsAuthenticated)
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            }
            else
            {
                userId = "anonymous_" + HttpContext.Session.GetString(SessionKey);
            }

            var histories = _context.ProductViewHistories.Where(h => h.UserID == userId);
            _context.ProductViewHistories.RemoveRange(histories);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


        // Phương thức để chuyển lịch sử từ anonymous sang user đã đăng nhập
        public async Task TransferAnonymousHistoryToUser(string anonymousUserId, ClaimsPrincipal user)
        {
            var authenticatedUserId = _userManager.GetUserId(user);
            var authenticatedUserName = _userManager.GetUserName(user);

            var anonymousHistories = await _context.ProductViewHistories
                .Where(h => h.GuestID == anonymousUserId)
                .ToListAsync();

            foreach (var history in anonymousHistories)
            {
                var existingHistory = await _context.ProductViewHistories
                    .FirstOrDefaultAsync(h => h.UserID == authenticatedUserId && h.ProductID == history.ProductID);

                if (existingHistory != null)
                {
                    existingHistory.ViewCount += history.ViewCount;
                    existingHistory.ViewedDate = DateTime.UtcNow;
                    _context.ProductViewHistories.Remove(history);
                }
                else
                {
                    history.UserID = authenticatedUserId;
                    history.UserName = authenticatedUserName;
                    history.GuestID = null; // clear guest ID
                }
            }

            await _context.SaveChangesAsync();
        }

    }
}