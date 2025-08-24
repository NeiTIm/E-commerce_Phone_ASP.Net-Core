using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class ProductViewHistoryModel
    {
        [Key]
        public int ProductViewHistoryID { get; set; }

        
        public string? UserID { get; set; }  // Liên kết với người dùng (IdentityUser)
                                             
        public string? GuestID { get; set; }// Nếu là guest
        public string? UserName { get; set; }  // Tên người dùng (nếu cần thiết)

        [Required]
        public int ProductID { get; set; }  // Liên kết với sản phẩm đã xem

        public DateTime ViewedDate { get; set; }  // Thời gian xem

        public int ViewCount { get; set; }  // Số lần xem sản phẩm

        // Liên kết với sản phẩm
        public ProductModel Product { get; set; }

        // Liên kết với người dùng (Identity)
        public AppUserModel? User { get; set; }
    }
}
