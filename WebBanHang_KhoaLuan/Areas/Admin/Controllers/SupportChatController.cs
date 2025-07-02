using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Support")]
    public class SupportChatController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUserModel> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public SupportChatController(AppDbContext context, UserManager<AppUserModel> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var customerRole = await _roleManager.Roles.FirstOrDefaultAsync(r => r.Name == "Customer");
            if (customerRole == null)
            {
                ViewBag.Customers = new List<AppUserModel>();
                ViewBag.UnreadMessages = new Dictionary<string, int>();
                ViewBag.SupportUsers = new List<AppUserModel>();
                ViewBag.IsAdmin = User.IsInRole("Admin");
                return View();
            }

            var customersWithMessages = await (from user in _context.Users
                                               join ur in _context.UserRoles on user.Id equals ur.UserId
                                               join m in _context.Messages on user.Id equals m.SenderId into messages
                                               where ur.RoleId == customerRole.Id
                                               select new
                                               {
                                                   Customer = user,
                                                   UnreadCount = messages.Count(m => !m.IsRead)
                                               }).ToListAsync();

            var activeCustomers = customersWithMessages
                .Where(c => _context.Messages.Any(m => m.SenderId == c.Customer.Id))
                .Select(c => c.Customer)
                .ToList();

            var unreadMessages = customersWithMessages
                .ToDictionary(c => c.Customer.Id, c => c.UnreadCount);

            var supportUsers = await (from user in _context.Users
                                      join ur in _context.UserRoles on user.Id equals ur.UserId
                                      where _roleManager.Roles.Where(r => r.Name == "Support").Select(r => r.Id).Contains(ur.RoleId)
                                      select user).ToListAsync();

            ViewBag.Customers = activeCustomers;
            ViewBag.UnreadMessages = unreadMessages;
            ViewBag.SupportUsers = supportUsers;
            ViewBag.IsAdmin = User.IsInRole("Admin");

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetMessages(string customerId, int page = 1, int pageSize = 20)
        {
            if (string.IsNullOrEmpty(customerId))
                return BadRequest("CustomerId không hợp lệ.");

            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!User.IsInRole("Admin"))
            {
                var hasAccess = await _context.Messages.AnyAsync(m => m.SenderId == customerId && m.ReceiverId == currentUserId);
                if (!hasAccess)
                    return Forbid("Bạn không có quyền xem cuộc trò chuyện này.");
            }

            var messages = await _context.Messages
                .Include(m => m.Sender)
                .Where(m => m.SenderId == customerId || m.ReceiverId == customerId)
                .OrderBy(m => m.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new
                {
                    m.Id,
                    m.Content,
                    m.Timestamp,
                    SenderName = m.Sender.UserName
                })
                .ToListAsync();

            var unreadMessages = _context.Messages
                .Where(m => m.SenderId == customerId && !m.IsRead);
            foreach (var message in unreadMessages)
            {
                message.IsRead = true;
            }
            await _context.SaveChangesAsync();

            return Json(new { messages, totalCount = await _context.Messages.CountAsync(m => m.SenderId == customerId || m.ReceiverId == customerId) });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AssignConversation(string customerId, string supportId)
        {
            try
            {
                var messages = _context.Messages
                    .Where(m => m.SenderId == customerId && m.ReceiverId == null);
                foreach (var message in messages)
                {
                    message.ReceiverId = supportId;
                }
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi khi phân công: {ex.Message}" });
            }
        }
    }
}