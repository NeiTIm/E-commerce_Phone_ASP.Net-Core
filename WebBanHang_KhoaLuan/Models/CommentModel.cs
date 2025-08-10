using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class CommentModel
    {
        [Key]
        public int CommentID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [ForeignKey("ProductID")]
        public ProductModel Product { get; set; }

        public string? UserID { get; set; } // ID của người dùng, nullable cho người dùng ẩn danh

        [ForeignKey("UserID")]
        public AppUserModel? User { get; set; } // Liên kết với AppUserModel, nullable

        [StringLength(50, ErrorMessage = "Tên không được quá 50 ký tự.")]
        public string? GuestName { get; set; } // Tên tạm thời cho người dùng chưa đăng nhập

        [Required]
        [StringLength(1000, ErrorMessage = "Bình luận không được quá 1000 ký tự.")]
        public string Comment { get; set; } // Nội dung bình luận hoặc câu hỏi

        public bool? IsVerifiedPurchase { get; set; } // Xác minh người dùng đã mua sản phẩm

        [StringLength(1000, ErrorMessage = "Danh sách hình ảnh không được quá 1000 ký tự.")]
        public string? Images { get; set; } // Lưu danh sách URL hình ảnh (JSON)

        public int? ReplyToCommentID { get; set; } // ID của bình luận được trả lời (nếu có)

        [ForeignKey("ReplyToCommentID")]
        public CommentModel? ReplyToComment { get; set; } // Liên kết đến bình luận mẹ


        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public bool IsFeatured { get; set; } = false; // Mặc định không hiển thị

        //logic nghiệp vụ Tất cả mọi người đều có thể bình luận, nếu khách chưa đăng nhập thì sẽ lưu tên khách hàng vào GuestName,
        //khách hàng đã mua hàng thì  IsVerifiedPurchase= true=>xử lý tăng sự tin cậy của bình luận
        // mọi người có thể upload hình ảnh bình luận
        // nếu bình luận là trả lời bình luận khác thì ReplyToCommentID sẽ có giá trị, nếu không thì sẽ null
        // Mọi người có thể sửa bình luận của mình
        // Mọi người có thể xóa bình luận của mình, nhưng không thể xóa bình luận của người khác
        // Employee có thể xóa bình luận của người dùng

    }
}
