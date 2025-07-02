using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class ProductPerformanceModel
    {
        [Key]
        public int Id { get; set; }
        // Khóa chính, tự tăng

        [ForeignKey("Product")]
        public int ProductID { get; set; }
        // Khóa ngoại liên kết đến bảng Product

        public ProductModel Product { get; set; }
        // Điều hướng đến đối tượng sản phẩm tương ứng

        [Required]
        public string CPU { get; set; }
        // Tên vi xử lý (chip xử lý) của điện thoại
        // Ví dụ: "Apple A15 Bionic", "Snapdragon 8 Gen 2"

        public string RAM { get; set; }
        // Dung lượng và loại RAM
        // Ví dụ: "6GB LPDDR5", "8GB LPDDR4X"

        public string InternalStorage { get; set; }
        // Bộ nhớ trong (ROM) hỗ trợ
        // Ví dụ: "128GB, 256GB, 512GB"

        public string? StorageType { get; set; }
        // Loại bộ nhớ lưu trữ
        // Ví dụ: "UFS 3.1", "NVMe", "eMMC"

        public string? GPU { get; set; }
        // Bộ xử lý đồ họa
        // Ví dụ: "Adreno 740", "Apple GPU 4-core"

        public string? ChipFabrication { get; set; }
        // Công nghệ sản xuất chip
        // Ví dụ: "5nm", "4nm", "7nm"

        public int? BenchmarkScore { get; set; }
        // Điểm hiệu năng benchmark (Antutu, Geekbench...)
        // Ví dụ: 890000

        public string? OSVersion { get; set; }
        // Phiên bản hệ điều hành đi kèm
        // Ví dụ: "iOS 17", "Android 14", "OneUI 6.0"

        public string? Notes { get; set; }
        // Ghi chú bổ sung về hiệu năng
        // Ví dụ: "Hiệu năng ổn định, hỗ trợ chơi game tốt"
    }

}
