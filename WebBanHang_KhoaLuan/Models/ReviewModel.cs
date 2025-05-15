using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanHang_KhoaLuan.Models
{
    public class ReviewModel
    {
        [Key]
        public int ReviewID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [ForeignKey("ProductID")]
        public ProductModel Product { get; set; }

        [Required]
        public string UserID { get; set; } // ID của người dùng, có thể là User.UserID hoặc AppUserModel ID

        [ForeignKey("UserID")]
        public AppUserModel User { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Đánh giá phải từ 1 đến 5 sao.")]
        public int Rating { get; set; } // Đánh giá sao

        [Required]
        [StringLength(1000, ErrorMessage = "Bình luận không được quá 1000 ký tự.")]
        public string Comment { get; set; } // Nội dung bình luận

        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
