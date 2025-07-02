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
    [Authorize(Roles = "Admin")]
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
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var notifications = await _context.Notifications
                .Include(n => n.NotificationUsers)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return View(notifications);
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
            model.IsSent = true;
            _context.Notifications.Add(model);
            await _context.SaveChangesAsync();

            var notificationDto = new
            {
                title = model.Title,
                message = model.Message,
                imageUrl = model.ImageUrl,
                link = model.Link,
                createdAt = model.CreatedAt
            };

            // Nếu gửi cá nhân
            if (model.IsPersonal && !string.IsNullOrEmpty(model.TargetUserId))
            {
                var user = await _context.Users.FindAsync(model.TargetUserId);
                if (user != null)
                {
                    _context.NotificationUsers.Add(new NotificationUserModel
                    {
                        NotificationId = model.Id,
                        UserId = user.Id,
                        IsRead = false,
                        ReceivedAt = DateTime.UtcNow
                    });

                    await _hub.Clients.Group($"user_{user.Id}")
                        .SendAsync("ReceiveNotification", notificationDto);
                }
            }
            // Nếu gửi danh sách user được chọn
            else if (model.SentToAuthenticated && SelectedUserIds.Any())
            {
                foreach (var userId in SelectedUserIds)
                {
                    _context.NotificationUsers.Add(new NotificationUserModel
                    {
                        NotificationId = model.Id,
                        UserId = userId,
                        IsRead = false,
                        ReceivedAt = DateTime.UtcNow
                    });

                    await _hub.Clients.Group($"user_{userId}")
                        .SendAsync("ReceiveNotification", notificationDto);
                }
            }
            // Gửi toàn bộ khách đăng nhập
            else if (model.SentToAuthenticated)
            {
                var allUsers = await _context.Users.ToListAsync();
                foreach (var user in allUsers)
                {
                    _context.NotificationUsers.Add(new NotificationUserModel
                    {
                        NotificationId = model.Id,
                        UserId = user.Id,
                        IsRead = false,
                        ReceivedAt = DateTime.UtcNow
                    });

                    await _hub.Clients.Group($"user_{user.Id}")
                        .SendAsync("ReceiveNotification", notificationDto);
                }
            }

            // Gửi cho khách chưa đăng nhập
            if (model.SentToUnauthenticated)
            {
                await _hub.Clients.All.SendAsync("ReceiveNotification", notificationDto);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        //[HttpPost]
        //public async Task<IActionResult> CreateNotification(NotificationModel model)
        //{
        //    model.CreatedAt = DateTime.Now;
        //    model.IsSent = true; // gửi ngay
        //    _context.Notifications.Add(model);
        //    await _context.SaveChangesAsync();

        //    // Gửi thông báo realtime
        //    var notificationDto = new
        //    {
        //        title = model.Title,
        //        message = model.Message,
        //        imageUrl = model.ImageUrl,
        //        link = model.Link,
        //        createdAt = model.CreatedAt
        //    };

        //    // Gửi cá nhân
        //    if (model.IsPersonal && !string.IsNullOrEmpty(model.TargetUserId))
        //    {
        //        var targetUser = await _context.Users.FindAsync(model.TargetUserId);
        //        if (targetUser != null)
        //        {
        //            // Lưu trạng thái đã nhận
        //            _context.NotificationUsers.Add(new NotificationUserModel
        //            {
        //                NotificationId = model.Id,
        //                UserId = targetUser.Id,
        //                IsRead = false,
        //                ReceivedAt = DateTime.UtcNow
        //            });

        //            // Gửi realtime
        //            await _hub.Clients.Group($"user_{targetUser.Id}")
        //                .SendAsync("ReceiveNotification", notificationDto);
        //        }
        //    }
        //    // Gửi theo nhóm
        //    //else if (!string.IsNullOrEmpty(model.TargetGroup))
        //    //{
        //    //    var groupUsers = await _context.Users
        //    //        .Where(u => u.Group == model.TargetGroup) // Bạn cần có cột Group trong AppUserModel
        //    //        .ToListAsync();

        //    //    foreach (var user in groupUsers)
        //    //    {
        //    //        _context.NotificationUsers.Add(new NotificationUserModel
        //    //        {
        //    //            NotificationId = model.Id,
        //    //            UserId = user.Id,
        //    //            IsRead = false,
        //    //            ReceivedAt = DateTime.UtcNow
        //    //        });
        //    //    }

        //    //    await _hub.Clients.Group($"group_{model.TargetGroup}")
        //    //        .SendAsync("ReceiveNotification", notificationDto);
        //    //}
        //    // Gửi toàn bộ người dùng (có thể phân biệt logged/unlogged)
        //    else
        //    {
        //        if (model.SentToAuthenticated)
        //        {
        //            var allUsers = await _context.Users.ToListAsync();
        //            foreach (var user in allUsers)
        //            {
        //                _context.NotificationUsers.Add(new NotificationUserModel
        //                {
        //                    NotificationId = model.Id,
        //                    UserId = user.Id,
        //                    IsRead = false,
        //                    ReceivedAt = DateTime.UtcNow
        //                });

        //                await _hub.Clients.Group($"user_{user.Id}")
        //                    .SendAsync("ReceiveNotification", notificationDto);
        //            }
        //        }

        //        if (model.SentToUnauthenticated)
        //        {
        //            // Khách chưa đăng nhập không có userId
        //            await _hub.Clients.All.SendAsync("ReceiveNotification", notificationDto);
        //        }
        //    }

        //    await _context.SaveChangesAsync();
        //    return RedirectToAction("Index", "Notification");
        //}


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






    }
}
