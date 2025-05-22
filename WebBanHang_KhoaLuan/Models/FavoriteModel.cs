using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class FavoriteModel
    {
        [Key]
        public int FavoriteID { get; set; }

        [Required]
        public string UserID { get; set; } // ID của người dùng, có thể là User.UserID hoặc AppUserModel ID

        [ForeignKey("UserID")]
        public AppUserModel User { get; set; }

        // Khóa ngoại đến Product
        [ForeignKey("ProductID")]
        public int ProductID { get; set; }
        public ProductModel Product { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
