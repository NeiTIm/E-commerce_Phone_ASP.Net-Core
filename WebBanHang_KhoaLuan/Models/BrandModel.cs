using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    // Lớp Brand đại diện cho một thương hiệu trong hệ thống bán hàng
    public class BrandModel
    {
        // Chỉ định BrandID là khóa chính của bảng Brand
        [Key]
        public int BrandID { get; set; }

        // Thuộc tính Name: Yêu cầu phải nhập tên thương hiệu và có độ dài tối đa 255 ký tự
        [Required(ErrorMessage = "Yêu cầu nhập tên thương hiệu")]
        [StringLength(255)] // Giới hạn độ dài của tên thương hiệu
        public string Name { get; set; }

        // Thuộc tính Description: Yêu cầu phải nhập mô tả cho thương hiệu
        [Required(ErrorMessage = "Yêu cầu nhập mô tả thương hiệu")]
        public string Description { get; set; }

        // Thuộc tính Slug: Thường dùng để tạo đường dẫn thân thiện với người dùng trong URL
        public string? Slug { get; set; }

        // Thuộc tính DateCreated: Lưu ngày tháng khi thương hiệu được tạo ra
        public DateTime DateCreated { get; set; }

        // Thuộc tính DateUpdated: Lưu ngày tháng khi thương hiệu được cập nhật
        public DateTime? DateUpdated { get; set; }

        // Thuộc tính Status: Lưu trạng thái của thương hiệu (ví dụ: 1 = hoạt động, 0 = khóa)
        public int Status { get; set; }

        // Thuộc tính Navigation Property: Liên kết một thương hiệu với các sản phẩm của nó
        // Một thương hiệu có thể có nhiều sản phẩm liên quan
        public ICollection<ProductModel>? Products { get; set; }
    }

}
