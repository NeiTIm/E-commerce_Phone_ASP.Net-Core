using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebBanHang_KhoaLuan.Areas.Admin.Repository.State;

namespace WebBanHang_KhoaLuan.Models
{
    public class OrderModel
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        [StringLength(50)]
        public string OrderCode { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ShippingCost { get; set; }

        [StringLength(50)]
        public string? PaymentMethod { get; set; }

        // Mã voucher áp dụng cho toàn bộ đơn hàng
        [ForeignKey("VoucherId")]
        public int? VoucherId { get; set; }

        // Mối quan hệ với VoucherModel
        public VoucherModel? Voucher { get; set; }
        public string? VoucherCode { get; set; }/// có vấn đề ở đây vì sẽ gây ra sự dư thừa dữ liệu, nhưng để tránh lỗi khi hiển thị voucher đã áp dụng trong đơn hàng

        [Required]
        [StringLength(100)]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        public string UserEmail { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        [Required]
        [StringLength(500)]
        public string Address { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public int Status { get; set; }

        [StringLength(100)]
        public string? StatusDescription { get; set; }

        public DateTime? EstimatedDeliveryDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [StringLength(50)]
        public string? PaymentStatus { get; set; }

        public DateTime? PaymentDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountAmount { get; set; }


        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public AppUserModel? User { get; set; }

        public List<OrderDetailModel> OrderDetails { get; set; } = new List<OrderDetailModel>();

        public void SetState(IOrderState state)
        {
            state.Handle(this);
        }
    }
}