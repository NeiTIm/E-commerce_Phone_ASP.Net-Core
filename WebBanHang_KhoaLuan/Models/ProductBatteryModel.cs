using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class ProductBatteryModel
    {
        [Key]
        public int Id { get; set; } // Khóa chính tự tăng

        [ForeignKey("Product")]
        public int ProductID { get; set; } // Khóa ngoại liên kết đến sản phẩm
        public ProductModel Product { get; set; } // Điều hướng đến sản phẩm tương ứng

        [Required]
        public string BatteryCapacity { get; set; } // Dung lượng pin, ví dụ: "3.227 mAh"

        public string? BatteryType { get; set; } // Loại pin, ví dụ: "Li-Ion", "Li-Po"

        public string? UseTime { get; set; } // Thời gian sử dụng"

        public string? StandbyTime { get; set; } // Thời gian chờ (nếu có), ví dụ: "300 giờ"

        public bool? FastChargingSupport { get; set; } // Có hỗ trợ sạc nhanh hay không

        public int? FastChargingWattage { get; set; } // Công suất sạc nhanh, đơn vị tính là W (Watts), ví dụ: 20

        public bool? WirelessChargingSupport { get; set; } // Có hỗ trợ sạc không dây hay không

        public bool? ReverseChargingSupport { get; set; } // Có hỗ trợ sạc ngược (sạc cho thiết bị khác) hay không

        public string? ChargingPortType { get; set; } // Loại cổng sạc, ví dụ: "USB-C", "Lightning"

        public string? Notes { get; set; } // Ghi chú bổ sung về pin hoặc sạc (nếu có)
    }

}
