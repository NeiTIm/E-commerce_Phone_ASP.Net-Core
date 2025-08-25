using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Service.Voucher
{
    public class DailyVoucherResetService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public DailyVoucherResetService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;

                if (now.Hour == 0 && now.Minute == 0) // Chạy vào lúc 00:00 hàng ngày


                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                        // Lấy voucher FIRST2OFF
                        var voucher = await context.Vouchers
                            .FirstOrDefaultAsync(v => v.Code == "FIRST2OFF", stoppingToken);

                        if (voucher != null)
                        {
                            // Reset số lần dùng tối đa
                            voucher.MaxUsagePerUser = 1;
                            context.Vouchers.Update(voucher);

                            // Reset lại trạng thái UserVoucher hiện có
                            var userVouchers = await context.UserVouchers
                                .Include(uv => uv.Voucher)
                                .Where(uv => uv.Voucher.Code == "FIRST2OFF")
                                .ToListAsync(stoppingToken);

                            foreach (var uv in userVouchers)
                            {
                                uv.Status = "Chưa sử dụng";
                                uv.ReceivedDate = DateTime.Now;
                            }

                            // Gán cho tất cả user nếu chưa có
                            var users = await context.Users.ToListAsync(stoppingToken);
                            foreach (var user in users)
                            {
                                bool hasVoucher = userVouchers.Any(uv => uv.UserID == user.Id);

                                if (!hasVoucher)
                                {
                                    context.UserVouchers.Add(new UserVoucherModel
                                    {
                                        UserID = user.Id,
                                        VoucherID = voucher.VoucherID,
                                        ReceivedDate = DateTime.Now,
                                        Status = "Chưa sử dụng"
                                    });
                                }
                            }

                            await context.SaveChangesAsync(stoppingToken);
                        }
                    }

                    // đợi 1 phút để tránh chạy nhiều lần trong cùng phút
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }

                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken); // check mỗi 30s
            }
        }
    }
}
