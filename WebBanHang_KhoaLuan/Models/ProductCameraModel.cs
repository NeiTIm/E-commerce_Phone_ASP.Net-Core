using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class ProductCameraModel
    {
        [Key]
        public int Id { get; set; } // Khóa chính, tự động tăng

        [ForeignKey("Product")]
        public int ProductID { get; set; } // Khóa ngoại liên kết đến bảng Product
        public ProductModel Product { get; set; } // Điều hướng đến sản phẩm tương ứng

        [Required]
        public string RearCameraSpecs { get; set; }
        // Thông số camera sau: độ phân giải, khẩu độ, cảm biến,...
        // Ví dụ: "Camera kép 12MP (chính: f/1.6, góc rộng: f/2.4)"

        public string? RearVideoRecording { get; set; }
        // Khả năng quay video từ camera sau
        // Ví dụ: "Quay video 4K HDR với Dolby Vision"

        [Required]
        public string FrontCameraSpecs { get; set; }
        // Thông số camera trước: độ phân giải, khẩu độ,...
        // Ví dụ: "12MP, f/2.2"

        public string? FrontVideoRecording { get; set; }
        // Khả năng quay video từ camera trước
        // Ví dụ: "Quay video 4K, slo-mo 120fps"

        public string? AdditionalFeatures { get; set; }
        // Các tính năng bổ sung: chụp đêm, xóa phông, AI, chống rung, v.v.
        // Ví dụ: "Cinematic Mode, Deep Fusion, Night Mode"

        public int? CameraCount { get; set; }
        // Số lượng ống kính ở mặt sau (nếu cần thể hiện riêng)
        // Ví dụ: 2, 3, 4

        public string? Notes { get; set; }
        // Ghi chú bổ sung khác về cụm camera
        // Ví dụ: "Khả năng zoom 5x quang học, hỗ trợ macro"
    }

}
