using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Service.Slider
{
    public class SliderStatusUpdateService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly TimeSpan _interval = TimeSpan.FromMinutes(1); // kiểm tra mỗi phút

        public SliderStatusUpdateService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    var expiredSliders = await db.Sliders
                        .Where(s => s.EndDate.HasValue && s.EndDate.Value <= DateTime.Now && s.Status != 0)
                        .ToListAsync();

                    if (expiredSliders.Any())
                    {
                        foreach (var slider in expiredSliders)
                        {
                            slider.Status = 0;
                        }

                        await db.SaveChangesAsync();
                    }
                }

                await Task.Delay(_interval, stoppingToken);
            }
        }
    }
}
