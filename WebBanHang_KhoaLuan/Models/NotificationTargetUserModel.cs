using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanHang_KhoaLuan.Models
{
    public class NotificationTargetUserModel
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("NotificationId")]
        public int NotificationId { get; set; }
        [ForeignKey("UserId")]
        public string UserId { get; set; }

        public NotificationModel Notification { get; set; }
        public AppUserModel User { get; set; }
    }
}
