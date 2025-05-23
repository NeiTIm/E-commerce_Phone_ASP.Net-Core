using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebBanHang_KhoaLuan.Models;

public class SpinRewardModel
{
    [Key]
    public int ID { get; set; }

    public string RewardType { get; set; } // "voucher", "point", "none"

    public int? Value { get; set; } // Giá trị điểm nếu là point

    public int? VoucherID { get; set; }

    [ForeignKey("VoucherID")]
    public virtual VoucherModel? Voucher { get; set; }

    public double Probability { get; set; } // xác suất xuất hiện phần thưởng này
    public string Message { get; set; }     // tin nhắn hiển thị khi nhận thưởng
}
