using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanHang_KhoaLuan.Models
{
    public class InventoryTransactionModel
    {
        [Key]
        public int TransactionID { get; set; }

        [ForeignKey("ProductID")]
        public int ProductID { get; set; }
        public virtual ProductModel Product { get; set; } // Thông tin sản phẩm liên quan đến giao dịch
        [ForeignKey("ProductVariantID")]
        public int? ProductVariantID { get; set; }
        public virtual ProductVariantModel? ProductVariant { get; set; } // Thông tin biến thể sản phẩm (nếu có)
        public int Quantity { get; set; }
        public int? StockQuantity { get; set; } // Số lượng tồn kho sau giao dịch
        public string TransactionType { get; set; } // "in" or "out"
        public DateTime TransactionDate { get; set; }
        [Required(ErrorMessage = "Yêu cầu nhập lý do giao dịch")]
        public string Reason { get; set; }
        [ForeignKey("EmployeeID")]
        public string EmployeeID { get; set; } // ID của người thực hiện giao dịch
        public virtual AppUserModel User { get; set; } // Thông tin người dùng thực hiện giao dịch
     
        public DateTime CreatedDate { get; set; } = DateTime.Now; // Ngày tạo giao dịch
        public DateTime? UpdatedDate { get; set; } = DateTime.Now; // Ngày cập nhật giao dịch
        [ForeignKey("SupplierID")]
        public int? SupplierID { get; set; } // ID của nhà cung cấp (nếu có)
        public virtual SupplierModel? Supplier { get; set; } // Thông tin nhà cung cấp (nếu có)

        [Required(ErrorMessage = "Yêu cầu nhập giá vốn")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CapitalPrice { get; set; }
    }
}
