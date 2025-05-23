using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebBanHang_KhoaLuan.Models;

public class PointToVoucherExchangeModel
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

    public int PointsSpent { get; set; }

    public DateTime ExchangeDate { get; set; } = DateTime.Now;
}
