using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanHang_KhoaLuan.Models
{
    public class NotificationUserModel
    {
        [Key]
        public int Id { get; set; }

       
        [ForeignKey("NotificationId")]
        public int NotificationId { get; set; }
        public NotificationModel Notification { get; set; }
      
        [ForeignKey("UserId")]
        public string UserId { get; set; }
        public AppUserModel User { get; set; }
        // Trạng thái đã đọc hay chưa
        public bool IsRead { get; set; } = false;

        // Thời điểm nhận thông báo
        public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;

        // Thời điểm người dùng đọc thông báo (nếu có)
        public DateTime? ReadAt { get; set; }

      
    }

}
