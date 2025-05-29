using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class SupplierModel
    {
        [Key]
        public int SupplierID { get; set; } // ID của nhà cung cấp
        [Required]
        [StringLength(255)]
        public string SupplierName { get; set; } // Tên nhà cung cấp
        [StringLength(255)]
        public string? ContactPerson { get; set; } // Tên người liên hệ
        [StringLength(50)]
        public string? PhoneNumber { get; set; } // Số điện thoại liên hệ
        [StringLength(255)]
        public string? Email { get; set; } // Email liên hệ
        [StringLength(500)]
        public string? Address { get; set; } // Địa chỉ nhà cung cấp

        public DateTime CreatedDate { get; set; } = DateTime.Now; // Ngày tạo nhà cung cấp
        public DateTime? UpdatedDate { get; set; } // Ngày cập nhật nhà cung cấp
    }
}
