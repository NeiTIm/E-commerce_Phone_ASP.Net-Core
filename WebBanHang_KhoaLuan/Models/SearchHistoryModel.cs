using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class SearchHistoryModel
    {
        [Key]
        public int Id { get; set; } // Mã định danh duy nhất cho mỗi tìm kiếm
        public string UserId { get; set; } // Mã người dùng (FK)

        public string SearchQuery { get; set; } // Cụm từ tìm kiếm
        public DateTime SearchDate { get; set; } // Thời gian tìm kiếm được thực hiện
        public string DeviceInfo { get; set; } // Thông tin thiết bị người dùng sử dụng
        public int SearchResultsCount { get; set; } // Số lượng kết quả tìm kiếm trả về
        public string Location { get; set; } // Vị trí của người dùng (tuỳ chọn)

        // Liên kết đến bảng Users (ASP.NET Core Identity)
        public virtual AppUserModel User { get; set; }
    }
}
