using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class MessageModel
    {
        /// <summary>
        /// Lưu ý là khi làm chức năng chat hỗ trợ đay giống như 1 ô cửa sổ chat nhanh để khách hành có thể hỏi đáp với (Admin/Support) 
        /// Đặt biệt khi chat phải lấy được Tên User hiện thị 
        /// </summary>
        [Key]
        public int Id { get; set; }
        // Khóa chính của bảng Message, tự động tăng, duy nhất xác định mỗi tin nhắn.

        // Cho phép nullable để tránh lỗi cascade delete
        public string? SenderId { get; set; }
        // Id người gửi tin nhắn, kiểu string (thường là UserId của AppUserModel).
        // Nullable để tránh lỗi khi người dùng bị xóa (cascade delete).

        [ForeignKey(nameof(SenderId))]
        public virtual AppUserModel? Sender { get; set; }
        // Quan hệ khóa ngoại tới bảng người dùng (AppUserModel) tương ứng với SenderId.
        // Dùng để truy cập thông tin chi tiết người gửi như tên, avatar...

        public string? ReceiverId { get; set; }
        // Id người nhận tin nhắn, cũng có thể null, dùng kiểu string.
        // Nullable để tránh lỗi cascade delete nếu người nhận bị xóa.

        [ForeignKey(nameof(ReceiverId))]
        public virtual AppUserModel? Receiver { get; set; }
        // Quan hệ khóa ngoại tới AppUserModel tương ứng với ReceiverId,
        // dùng để lấy thông tin người nhận.

        public string Content { get; set; }
        // Nội dung của tin nhắn.

        public DateTime Timestamp { get; set; }
        // Thời gian gửi tin nhắn, dùng để sắp xếp và hiển thị theo thứ tự.

        public bool IsRead { get; set; }
        // Trạng thái tin nhắn đã được đọc hay chưa, giúp đánh dấu tin nhắn chưa xem.

      
    }
}
