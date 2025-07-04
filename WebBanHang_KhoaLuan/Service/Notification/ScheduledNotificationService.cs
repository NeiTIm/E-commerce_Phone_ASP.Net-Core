using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Areas.Admin.Controllers;
using WebBanHang_KhoaLuan.Hubs;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Service.Notification
{
    public class ScheduledNotificationService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public ScheduledNotificationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var hub = scope.ServiceProvider.GetRequiredService<IHubContext<NotificationHub>>();

                var now = DateTime.Now;

                var scheduledNotifications = await db.Notifications
                    .Where(n => n.ScheduledAt <= now && n.IsSent == false)
                    .ToListAsync();

                foreach (var noti in scheduledNotifications)
                {
                    var controller = new NotificationController(db, null, null, null, hub);
                    await controller.SendNotificationAsync(noti);
                }


                await db.SaveChangesAsync();

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); // kiểm tra mỗi phút
            }
        }

    }

}
