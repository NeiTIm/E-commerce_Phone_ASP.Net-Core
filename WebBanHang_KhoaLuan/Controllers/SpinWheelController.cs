using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class SpinWheelController : Controller
    {
        private readonly AppDbContext _context;

        public SpinWheelController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var userSpinTicket = _context.UserSpinTickets.FirstOrDefault(ust => ust.UserID == userId);
            var spinRewardsList = _context.SpinRewards.ToList() ?? new List<SpinRewardModel>();

            var model = new SpinViewModel
            {
                UserSpinTickets = userSpinTicket,
                Tickets = userSpinTicket?.Tickets ?? 0,
                SpinRewardsList = spinRewardsList, // Ensure not null
                Message = spinRewardsList.Any() ? "" : "Chưa có phần thưởng nào được cấu hình.",
                RewardType = "",
                SegmentIndex = 0
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Spin()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var userSpinTicket = await _context.UserSpinTickets.FirstOrDefaultAsync(ust => ust.UserID == userId);
            if (userSpinTicket == null || userSpinTicket.Tickets <= 0)
            {
                return View("Index", new SpinViewModel
                {
                    Tickets = userSpinTicket?.Tickets ?? 0,
                    SpinRewardsList = _context.SpinRewards.ToList() ?? new List<SpinRewardModel>(),
                    Message = "Không đủ lượt quay."
                });
            }

            // Trừ 1 lượt quay
            userSpinTicket.Tickets -= 1;
            _context.UserSpinTickets.Update(userSpinTicket);
            await _context.SaveChangesAsync();

            // Lấy danh sách phần thưởng
            var rewards = await _context.SpinRewards.ToListAsync();
            if (!rewards.Any())
            {
                return View("Index", new SpinViewModel
                {
                    Tickets = userSpinTicket.Tickets,
                    SpinRewardsList = new List<SpinRewardModel>(),
                    Message = "Chưa có phần thưởng nào được cấu hình."
                });
            }

            // Chọn phần thưởng dựa trên xác suất
            var totalProbability = rewards.Sum(r => r.Probability);
            var randomValue = new Random().NextDouble() * totalProbability;
            double cumulative = 0;
            SpinRewardModel selectedReward = null;
            int segmentIndex = 0;

            for (int i = 0; i < rewards.Count; i++)
            {
                cumulative += rewards[i].Probability;
                if (randomValue <= cumulative)
                {
                    selectedReward = rewards[i];
                    segmentIndex = i;
                    break;
                }
            }
            selectedReward ??= rewards.Last();
            segmentIndex = segmentIndex == 0 ? rewards.Count - 1 : segmentIndex;

            // Xử lý phần thưởng được chọn
            var spinLog = new UserSpinLogModel
            {
                UserID = userId,
                SpinDate = DateTime.Now,
                RewardID = selectedReward.ID,
                PointValue = null,
                VoucherID = null,
                SpinTicketChange = selectedReward.RewardType == "ticket" ? 1 : 0
            };

            string resultMessage = selectedReward.Message;

            switch (selectedReward.RewardType)
            {
                case "point":
                    var wallet = await _context.UserPointWallets.FirstOrDefaultAsync(w => w.UserID == userId);
                    if (wallet == null)
                    {
                        wallet = new UserPointWalletModel { UserID = userId, Points = 0 };
                        _context.UserPointWallets.Add(wallet);
                    }
                    wallet.Points += selectedReward.Value ?? 0;
                    spinLog.PointValue = selectedReward.Value;
                    resultMessage = $"Bạn nhận được {selectedReward.Value} điểm thưởng!";
                    break;

                //case "voucher":
                //    var voucher = await _context.Vouchers
                //        .FirstOrDefaultAsync(v => v.VoucherID == selectedReward.VoucherID && v.Status && v.Quantity > 0 && v.EndDate > DateTime.Now);
                //    if (voucher != null)
                //    {
                //        var userVoucher = new UserVoucherModel
                //        {
                //            UserID = userId,
                //            VoucherID = voucher.VoucherID,
                //            ReceivedDate = DateTime.Now,
                //            Status = "Chưa sử dụng"
                //        };
                //        _context.UserVouchers.Add(userVoucher);
                //        voucher.Quantity -= 1;
                //        spinLog.VoucherID = voucher.VoucherID;
                //        resultMessage = $"Bạn nhận được voucher: {voucher.Code}!";
                //    }
                //    else
                //    {
                //        resultMessage = "Voucher đã hết hoặc không khả dụng, hãy thử lại!";
                //        spinLog.RewardID = rewards.FirstOrDefault(r => r.RewardType == "none")?.ID;
                //        segmentIndex = rewards.FindIndex(r => r.RewardType == "none");
                //    }
                //    break;
                case "voucher":
                    var voucher = await _context.Vouchers
                        .FirstOrDefaultAsync(v => v.VoucherID == selectedReward.VoucherID
                                               && v.Status
                                               && v.Quantity > 0
                                               && v.EndDate > DateTime.Now);

                    if (voucher != null)
                    {
                        // Đếm số lần người dùng đã nhận voucher này
                        int userVoucherCount = await _context.UserVouchers
                            .CountAsync(uv => uv.UserID == userId && uv.VoucherID == voucher.VoucherID);

                        if (userVoucherCount >= voucher.MaxUsagePerUser)
                        {
                            resultMessage = $"Bạn đã nhận tối đa {voucher.MaxUsagePerUser} lần cho voucher \"{voucher.Code}\".";

                            // Gán phần thưởng "none" nếu có, để đảm bảo giao diện xử lý đúng
                            var noneReward = rewards.FirstOrDefault(r => r.RewardType == "none");
                            if (noneReward != null)
                            {
                                spinLog.RewardID = noneReward.ID;
                                segmentIndex = rewards.FindIndex(r => r.ID == noneReward.ID);
                            }
                            else
                            {
                                spinLog.RewardID = selectedReward.ID; // fallback nếu không có "none"
                            }
                        }
                        else
                        {
                            var userVoucher = new UserVoucherModel
                            {
                                UserID = userId,
                                VoucherID = voucher.VoucherID,
                                ReceivedDate = DateTime.Now,
                                Status = "Chưa sử dụng"
                            };

                            _context.UserVouchers.Add(userVoucher);
                            voucher.Quantity -= 1;
                            _context.Vouchers.Update(voucher);

                            spinLog.VoucherID = voucher.VoucherID;
                            spinLog.RewardID = selectedReward.ID;

                            resultMessage = $"Bạn nhận được voucher: {voucher.Code}!";
                        }
                    }
                    else
                    {
                        resultMessage = "Voucher đã hết hoặc không còn khả dụng.";

                        var noneReward = rewards.FirstOrDefault(r => r.RewardType == "none");
                        if (noneReward != null)
                        {
                            spinLog.RewardID = noneReward.ID;
                            segmentIndex = rewards.FindIndex(r => r.ID == noneReward.ID);
                        }
                        else
                        {
                            spinLog.RewardID = selectedReward.ID;
                        }
                    }
                    break;

                case "ticket":
                    userSpinTicket.Tickets += 1;
                    _context.UserSpinTickets.Update(userSpinTicket);
                    resultMessage = "Bạn nhận được 1 lượt quay miễn phí!";
                    break;

                case "none":
                    resultMessage = "Chúc bạn may mắn lần sau!";
                    break;
            }

            // Lưu log lượt quay và các thay đổi
            _context.UserSpinLogs.Add(spinLog);
            await _context.SaveChangesAsync();

            var model = new SpinViewModel
            {
                Tickets = userSpinTicket.Tickets,
                SpinRewardsList = rewards,
                Message = resultMessage,
                RewardType = selectedReward.RewardType,
                SegmentIndex = segmentIndex
            };

            return View("Index", model);
        }
    }

    
    /// ViewModel chứa dữ liệu cho vòng quay may mắn.
    public class SpinViewModel
    {
        public UserSpinTicketModel UserSpinTickets { get; set; } // Thông tin lượt quay của người dùng
        public List<SpinRewardModel> SpinRewardsList { get; set; } // Danh sách phần thưởng
        public SpinRewardModel SpinReward { get; set; } // Phần thưởng vừa nhận
        public int Tickets { get; set; } // Số lượt quay còn lại
        public string Message { get; set; } // Thông báo kết quả hoặc trạng thái
        public string RewardType { get; set; } // Loại phần thưởng nhận được
        public int SegmentIndex { get; set; } // Vị trí phần thưởng trên bánh quay
    }

}