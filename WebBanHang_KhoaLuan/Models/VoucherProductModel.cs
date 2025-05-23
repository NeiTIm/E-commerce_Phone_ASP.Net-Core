using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebBanHang_KhoaLuan.Models;

public class VoucherProductModel
{
    [Key]
    public int ID { get; set; }

    public int VoucherID { get; set; }

    [ForeignKey("VoucherID")]
    public virtual VoucherModel Voucher { get; set; }

    public int ProductID { get; set; }

    [ForeignKey("ProductID")]
    public virtual ProductModel Product { get; set; } // <-- thay bằng ProductModel thay vì Product
}
