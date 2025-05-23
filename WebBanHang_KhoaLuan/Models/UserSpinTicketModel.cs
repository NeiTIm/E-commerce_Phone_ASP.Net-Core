using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanHang_KhoaLuan.Models
{
    public class UserSpinTicketModel // Quản lý lượt quay của người dùng
    {
        [Key]
        public int ID { get; set;}
        [ForeignKey("UserID")]
        public string? UserID { get; set; }
        public int Tickets { get; set; } = 0;
        public DateTime LastLoginDate { get; set; } // dùng để kiểm tra đăng nhập mỗi ngày
        public virtual AppUserModel? User { get; set; } // Tham chiếu đến người dùng trong bảng AppUserModel
    }
}
