using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebBanHang_KhoaLuan.Models;

public class WarrantyModel
{
    
    [Key]  // Đánh dấu trường này là khóa chính (Primary Key) của bảng bảo hành
    public int WarrantyID { get; set; }  // Mã bảo hành, dùng để xác định duy nhất bản ghi bảo hành

    public int? OrderDetailID { get; set; }  // Mã chi tiết đơn hàng, liên kết với bảng chi tiết đơn hàng (OrderDetailModel)
    [ForeignKey("OrderDetailID")]  // Liên kết OrderDetailID với bảng OrderDetailModel (chi tiết đơn hàng)
    public OrderDetailModel? OrderDetail { get; set; }  // Mô hình chi tiết đơn hàng liên kết với bảo hành
    // Liên kết với sản phẩm chính
    public int? ProductID { get; set; }  // Mã sản phẩm, liên kết với bảng sản phẩm (có thể là null nếu bảo hành liên quan đến biến thể sản phẩm)

    // Liên kết với biến thể sản phẩm
    public int? ProductVariantID { get; set; }  // Mã biến thể sản phẩm, nếu bảo hành áp dụng cho một biến thể (có thể là null nếu bảo hành áp dụng cho sản phẩm chính)

    [ForeignKey("ProductID")]  // Liên kết ProductID với bảng ProductModel (sản phẩm chính)
    public ProductModel? Product { get; set; }  // Mô hình sản phẩm chính liên kết với bảo hành

    [ForeignKey("ProductVariantID")]  // Liên kết ProductVariantID với bảng ProductVariantModel (biến thể sản phẩm)
    public ProductVariantModel? ProductVariant { get; set; }  // Mô hình biến thể sản phẩm liên kết với bảo hành

    [Required]  // Đảm bảo trường này không thể bỏ trống
    public string UserID { get; set; }  // Mã người dùng (ID người dùng) liên kết với bảng người dùng (AppUserModel)

    [ForeignKey("UserID")]  // Liên kết UserID với bảng AppUserModel (người dùng)
    public AppUserModel User { get; set; }  // Mô hình người dùng liên kết với bảo hành

    [Required]  // Đảm bảo trường này không thể bỏ trống
    public DateTime WarrantyStartDate { get; set; }  // Ngày bắt đầu bảo hành

    [Required]  // Đảm bảo trường này không thể bỏ trống
    public DateTime WarrantyEndDate { get; set; }  // Ngày kết thúc bảo hành

    [Required]  // Đảm bảo trường này không thể bỏ trống
                // Giới hạn độ dài chuỗi tối đa 255 ký tự
    public int WarrantyStatus { get; set; }  // Trạng thái bảo hành, ví dụ: "0:Active", "1:Expired", "2:Claimed"

    public DateTime? ClaimDate { get; set; }  // Ngày yêu cầu bảo hành (nếu có), có thể là null nếu không có yêu cầu bảo hành

    [StringLength(1000)]  // Giới hạn độ dài chuỗi tối đa 1000 ký tự
    public string? ClaimDetails { get; set; }  // Chi tiết yêu cầu bảo hành, có thể là null nếu không có yêu cầu bảo hành

    // Thêm trường để lưu thông tin về nhân viên xử lý yêu cầu bảo hành
    public string? ClaimedBy { get; set; }  // Nhân viên xử lý yêu cầu bảo hành

    [StringLength(1000)]
    public string? RejectionReason { get; set; }  // Lý do từ chối yêu cầu bảo hành

    // Thêm trường để theo dõi tình trạng yêu cầu bảo hành
    public string? ClaimStatus { get; set; }  // Trạng thái yêu cầu bảo hành, ví dụ: "Pending", "Approved", "Rejected"

    public DateTime CreatedDate { get; set; }  // Ngày tạo bản ghi bảo hành

    public DateTime? UpdatedDate { get; set; }  // Ngày cập nhật bản ghi bảo hành

    public string? ProofImages { get; set; } // Lưu đường dẫn ảnh, phân cách bằng ;

    public List<string> GetProofImageList()
    {
        return string.IsNullOrEmpty(ProofImages) ? new List<string>() : ProofImages.Split(';').ToList();
    }
   

}
