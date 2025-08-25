using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanHang_KhoaLuan.Models
{
    public class VoucherModel
    {
        [Key]
        public int VoucherID { get; set; }

        // Mã voucher, cần phải duy nhất trong hệ thống
        public string Code { get; set; }

        // Mô tả chi tiết về voucher (thông tin bổ sung, lý do hoặc nội dung voucher)
        public string Description { get; set; }

        // Loại giảm giá của voucher: có thể là 'percentage' (phần trăm) hoặc 'fixed' (giảm giá cố định)
        public string DiscountType { get; set; }

        // Giá trị giảm giá của voucher. Nếu là 'percentage', thì giá trị này là phần trăm (ví dụ: 10%),
        // nếu là 'fixed', thì giá trị này là số tiền giảm (ví dụ: 50.00 VND).
        // Đảm bảo giá trị chính xác cho DiscountValue
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MinOrderValue { get; set; }

        // Ngày bắt đầu hiệu lực của voucher (voucher chỉ có thể sử dụng sau ngày này)
        public DateTime StartDate { get; set; }

        // Ngày hết hạn của voucher (voucher không còn hiệu lực sau ngày này)
        public DateTime EndDate { get; set; }

        // Tổng số lượng voucher có sẵn (ví dụ: số lượng voucher mà hệ thống có thể phát hành)
        public int Quantity { get; set; }

        // Số lần tối đa mà một người dùng có thể sử dụng voucher này
        public int MaxUsagePerUser { get; set; }

        // Trạng thái của voucher: Đang hoạt động (true) hoặc đã hết hạn/khóa (false)
        public bool Status { get; set; }
        //
        public string ApplyScope { get; set; } // "Product", "ProductList", "All"

        public int? RequiredPoints { get; set; } // Số điểm cần để đổi voucher
                                              
        public virtual ICollection<VoucherProductModel> VoucherProducts { get; set; }
        public virtual ICollection<UserVoucherModel> UserVouchers { get; set; }
    }

}
