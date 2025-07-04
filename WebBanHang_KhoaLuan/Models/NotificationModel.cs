using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebBanHang_KhoaLuan.Models.Enums;
using WebBanHang_KhoaLuan.Models.Repository.Validation;

namespace WebBanHang_KhoaLuan.Models
{
    public class NotificationModel
    {
        // Mã định danh duy nhất của thông báo
        [Key]
        public int Id { get; set; }

        // Tiêu đề thông báo (ví dụ: "Khuyến mãi 50% hôm nay!")
        public string Title { get; set; }

        // Nội dung chi tiết của thông báo
        public string Message { get; set; }

        // Đường dẫn hình ảnh minh hoạ cho thông báo (nếu có)
        public string? ImageUrl { get; set; }

        // Liên kết đích khi người dùng click vào thông báo
        public string? Link { get; set; }

        // Thời điểm tạo thông báo
        public DateTime CreatedAt { get; set; }

        // Đánh dấu thông báo này có gửi cho khách đã đăng nhập hay không
        public bool SentToAuthenticated { get; set; }

        // Đánh dấu thông báo này có gửi cho khách chưa đăng nhập hay không
        public bool SentToUnauthenticated { get; set; }

        // Loại thông báo (khuyến mãi, sản phẩm mới, cập nhật hệ thống, v.v.)
        public NotificationType Type { get; set; }
        // Ngày hết hạn của thông báo (nếu có) — dùng để tự động ẩn/hủy bỏ
        public DateTime? ExpiredAt { get; set; }

        // Đánh dấu thông báo này có phải là thông báo cá nhân (gửi 1-1) hay không
        public bool IsPersonal { get; set; }

        // Mã người dùng nhận thông báo cá nhân (nếu IsPersonal = true)
        public string? TargetUserId { get; set; }

        // Nhóm người nhận (ví dụ: "vip", "north", "new-user") nếu gửi theo nhóm
        public string? TargetGroup { get; set; }

      
        // Thời gian lên lịch gửi thông báo (nếu có, dùng cho gửi sau)
        public DateTime? ScheduledAt { get; set; }

        // Trạng thái đã gửi hay chưa (dùng kết hợp với ScheduledAt)
        public bool? IsSent { get; set; }
        public ICollection<NotificationUserModel> NotificationUsers { get; set; }
        public ICollection<NotificationTargetUserModel> TargetUsers { get; set; }

    }


}
