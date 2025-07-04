using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models.Reponsitory;


public class UserNotificationController : Controller
{
    private readonly AppDbContext _context;

    public UserNotificationController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(bool onlyUnread = false)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            // KH chưa đăng nhập → xem public notifications
            var guestNoti = await _context.Notifications
                .Include(n => n.NotificationUsers)
                .Include(n => n.TargetUsers)
                .Where(n => n.SentToUnauthenticated == true
                         && n.IsSent == true
                         && (n.ExpiredAt == null || n.ExpiredAt > DateTime.Now))
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            ViewBag.IsGuest = true; // để ẩn nút "Đánh dấu đã đọc"
            return View("GuestIndex", guestNoti);
        }

        // KH đã đăng nhập
        var query = _context.NotificationUsers
            .Include(nu => nu.Notification)
            .Where(nu => nu.UserId == userId);

        if (onlyUnread)
        {
            query = query.Where(nu => !nu.IsRead);
        }

        var list = await query
            .OrderByDescending(nu => nu.ReceivedAt)
            .ToListAsync();

        ViewBag.IsGuest = false;
        return View(list); // view chính: Index.cshtml
    }


    // POST: /UserNotification/MarkAsRead/5
    [HttpPost]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        var record = await _context.NotificationUsers
            .FirstOrDefaultAsync(nu => nu.Id == id && nu.UserId == userId);

        if (record != null && !record.IsRead)
        {
            record.IsRead = true;
            record.ReadAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return Ok();
    }
}
