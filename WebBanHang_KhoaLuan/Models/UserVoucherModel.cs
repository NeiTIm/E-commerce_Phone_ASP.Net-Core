using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebBanHang_KhoaLuan.Models;

public class UserVoucherModel
{
    [Key]
    public int ID { get; set; }

    [Required]
    public string UserID { get; set; }

    [ForeignKey("UserID")]
    public virtual AppUserModel User { get; set; }

    public int VoucherID { get; set; }

    [ForeignKey("VoucherID")]
    public virtual VoucherModel Voucher { get; set; }

    public DateTime ReceivedDate { get; set; } = DateTime.Now;

    public string Status { get; set; } = "Chưa sử dụng"; // Đã sử dụng / Hết hạn
}
