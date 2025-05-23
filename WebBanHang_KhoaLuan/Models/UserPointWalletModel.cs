using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebBanHang_KhoaLuan.Models;

public class UserPointWalletModel
{
    [Key]
    public int ID { get; set; }

    [Required]
    public string UserID { get; set; }

    [ForeignKey("UserID")]
    public virtual AppUserModel User { get; set; }

    public int Points { get; set; } = 0;
}
