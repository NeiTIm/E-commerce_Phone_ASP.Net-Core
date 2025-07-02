using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Linq;
using System.Security.Claims;

using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUserModel> _userManager;

        public ChatController(AppDbContext context, UserManager<AppUserModel> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetConversation(int page = 1, int pageSize = 20)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Json(new { success = false, message = "Người dùng chưa đăng nhập." });

            var messages = await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Where(m => m.SenderId == currentUserId || m.ReceiverId == currentUserId)
                .OrderBy(m => m.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new
                {
                    m.Id,
                    m.Content,
                    m.Timestamp,
                    SenderId = m.SenderId,
                    SenderName = m.Sender.UserName,
                    ReceiverId = m.ReceiverId,
                    ReceiverName = m.Receiver != null ? m.Receiver.UserName : "Hỗ trợ",
                    IsCurrentUserSender = m.SenderId == currentUserId,
                    IsRead = m.IsRead
                })
                .ToListAsync();

            var unreadMessages = _context.Messages
                .Where(m => m.ReceiverId == currentUserId && !m.IsRead);
            foreach (var message in unreadMessages)
            {
                message.IsRead = true;
            }
            await _context.SaveChangesAsync();

            return Json(new { success = true, messages, totalCount = await _context.Messages.CountAsync(m => m.SenderId == currentUserId || m.ReceiverId == currentUserId) });
        }
        [HttpGet]
        public async Task<IActionResult> GetMessageById(int id)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Json(new { success = false, message = "Người dùng chưa đăng nhập." });

            var message = await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Where(m => m.Id == id && (m.SenderId == currentUserId || m.ReceiverId == currentUserId))
                .Select(m => new
                {
                    m.Id,
                    m.Content,
                    m.Timestamp,
                    SenderId = m.SenderId,
                    SenderName = m.Sender.UserName,
                    ReceiverId = m.ReceiverId,
                    ReceiverName = m.Receiver != null ? m.Receiver.UserName : "Hệ thống hỗ trợ",
                    IsCurrentUserSender = m.SenderId == currentUserId,
                    IsRead = m.IsRead
                })
                .FirstOrDefaultAsync();

            if (message == null)
                return Json(new { success = false, message = "Tin nhắn không tồn tại hoặc bạn không có quyền truy cập." });

            // Use Newtonsoft.Json to serialize the response
            var jsonResponse = JsonConvert.SerializeObject(new { success = true, message });
            return Content(jsonResponse, "application/json");
        }
    }
}
