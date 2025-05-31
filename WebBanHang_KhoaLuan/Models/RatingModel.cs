using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace WebBanHang_KhoaLuan.Models
{

    public class RatingModel
    {
        [Key]
        public int RatingID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [ForeignKey("ProductID")]
        public ProductModel Product { get; set; }

        [Required]
        public string UserID { get; set; } // ID của người dùng, liên kết với AppUserModel

        [ForeignKey("UserID")]
        public AppUserModel User { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Đánh giá phải từ 1 đến 5 sao.")]
        public int Rating { get; set; } // Điểm đánh giá từ 1 đến 5
        public bool? IsVerifiedPurchase { get; set; } // Xác minh người dùng đã mua sản phẩm
       
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}