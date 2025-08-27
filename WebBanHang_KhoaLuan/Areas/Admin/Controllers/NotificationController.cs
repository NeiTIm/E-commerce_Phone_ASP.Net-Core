using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Hubs;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;
using WebBanHang_KhoaLuan.Models.ViewModel.NotificationViewModel;


namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Support")]
    public class NotificationController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnviroment;
        private readonly UserManager<AppUserModel> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IHubContext<NotificationHub> _hub;
        public NotificationController(AppDbContext context, IWebHostEnvironment webHostEnvironment, UserManager<AppUserModel> userManager, RoleManager<IdentityRole> roleManager, IHubContext<NotificationHub> hub)
        {
            _context = context;
            _webHostEnviroment = webHostEnvironment;
            _userManager = userManager;
            _roleManager = roleManager;
            _hub = hub;
        }
        public async Task<IActionResult> Index()
        {
            var notifications = await _context.Notifications
                .Include(n => n.NotificationUsers)
                .ToListAsync();

            var model = new List<NotificationListViewModel>();

            foreach (var n in notifications)
            {
                string? targetUserName = null;
                if (n.IsPersonal && !string.IsNullOrEmpty(n.TargetUserId))
                {
                    targetUserName = await _context.Users
                        .Where(u => u.Id == n.TargetUserId)
                        .Select(u => u.FullName) // hoặc UserName
                        .FirstOrDefaultAsync();
                }

                model.Add(new NotificationListViewModel
                {
                    Notification = n,
                    TargetUserName = targetUserName
                });
            }

            return View(model);
        }

        public class NotificationListViewModel
        {
            public NotificationModel Notification { get; set; }
            public string? TargetUserName { get; set; }
        }




        [HttpGet]
        public async Task<IActionResult> CreateNotification()
        {
            var users = await _context.Users
              
                .Select(u => new SelectListItem
                {
                    Value = u.Id,
                    Text = u.UserName
                }).ToListAsync();

            ViewBag.Users = users;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateNotification(NotificationModel model, [FromForm] List<string> SelectedUserIds, IFormFile ImageFile)
        {


            // Lưu ảnh nếu có
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/media/notification");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                model.ImageUrl = "/media/notification/" + uniqueFileName;
            }



            model.CreatedAt = DateTime.Now;

            // Nếu là gửi sau thì không gửi ngay
            model.IsSent = model.ScheduledAt == null || model.ScheduledAt <= DateTime.Now;

            // Ghi vào bảng Notification trước để lấy được ID
            _context.Notifications.Add(model);
            await _context.SaveChangesAsync(); // model.Id có giá trị tại đây
                                               // Ghi danh sách người nhận (nếu có)
            if (SelectedUserIds != null && SelectedUserIds.Any())
            {
                foreach (var uid in SelectedUserIds)
                {
                    _context.TargetUsers.Add(new NotificationTargetUserModel
                    {
                        NotificationId = model.Id,
                        UserId = uid
                    });
                }
                await _context.SaveChangesAsync(); // ghi target
            }


            var notificationDto = new
            {
                title = model.Title,
                message = model.Message,
                imageUrl = model.ImageUrl,
                link = model.Link,
                createdAt = model.CreatedAt
            };

            // Nếu cần gửi ngay
            if ((bool)model.IsSent)

            {
                await SendNotificationAsync(model);
                await _context.SaveChangesAsync(); // lưu NotificationUsers
            }


            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task SendNotificationAsync(NotificationModel model)
        {
            var notificationDto = new
            {
                title = model.Title,
                message = model.Message,
                imageUrl = model.ImageUrl,
                link = model.Link,
                createdAt = model.CreatedAt
            };

            // Nếu là gửi cá nhân
            if (model.IsPersonal && !string.IsNullOrEmpty(model.TargetUserId))
            {
                _context.NotificationUsers.Add(new NotificationUserModel
                {
                    NotificationId = model.Id,
                    UserId = model.TargetUserId,
                    IsRead = false,
                    ReceivedAt = model.ScheduledAt ?? DateTime.UtcNow
                });

                await _hub.Clients.Group($"user_{model.TargetUserId}")
                    .SendAsync("ReceiveNotification", notificationDto);
            }
            else
            {
                // Lấy danh sách người dùng từ bảng phụ
                var userIds = await _context.TargetUsers
                    .Where(x => x.NotificationId == model.Id)
                    .Select(x => x.UserId)
                    .ToListAsync();

                foreach (var userId in userIds)
                {
                    _context.NotificationUsers.Add(new NotificationUserModel
                    {
                        NotificationId = model.Id,
                        UserId = userId,
                        IsRead = false,
                        ReceivedAt = model.ScheduledAt ?? DateTime.UtcNow
                    });

                    await _hub.Clients.Group($"user_{userId}")
                        .SendAsync("ReceiveNotification", notificationDto);
                }
            }

            // Gửi cho người chưa đăng nhập nếu có
            if (model.SentToUnauthenticated)
            {
                await _hub.Clients.All.SendAsync("ReceiveNotification", notificationDto);
            }

            model.IsSent = true;
        }


        public async Task<IActionResult> Details(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var notification = await _context.Notifications
                .Include(n => n.NotificationUsers)
                .Include(n => n.TargetUsers)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (notification == null)
            {
                return NotFound();
            }

            // Lấy tên người nhận nếu IsPersonal = true
            if (notification.IsPersonal && !string.IsNullOrEmpty(notification.TargetUserId))
            {
                var user = await _context.Users
                    .Where(u => u.Id == notification.TargetUserId)
                    .Select(u => u.FullName) // hoặc u.UserName
                    .FirstOrDefaultAsync();

                ViewBag.TargetUserName = user;
            }

            return View(notification);
        }




    }
}
