using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebBanHang_KhoaLuan.Models;

public class UserSpinLogModel
{
    [Key]
    public int ID { get; set; }

    [Required]
    public string UserID { get; set; }

    [ForeignKey("UserID")]
    public virtual AppUserModel User { get; set; }

    public DateTime SpinDate { get; set; }

    public int? RewardID { get; set; }

    [ForeignKey("RewardID")]
    public virtual SpinRewardModel? SpinReward { get; set; }

    public int? PointValue { get; set; }
    [ForeignKey("VoucherID")]
    public int? VoucherID { get; set; }
    public virtual VoucherModel? Voucher { get; set; }
    public int? SpinTicketChange { get; set; } // +1 or -1 or 0
}
