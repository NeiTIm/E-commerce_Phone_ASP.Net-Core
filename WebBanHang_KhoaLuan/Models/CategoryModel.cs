using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    // Lớp Category đại diện cho một danh mục trong hệ thống bán hàng
    public class CategoryModel
    {
        [Key]
        public int CategoryID { get; set; }
        [Required(ErrorMessage = "Yêu cầu nhập tên danh mục")]
        [StringLength(255)] 
        public string Name { get; set; }
        [Required(ErrorMessage = "Yêu cầu nhập mô tả danh mục")]
        public string Description { get; set; }
        public string? Slug { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? DateUpdated { get; set; }
        public int Status { get; set; }
        public ICollection<ProductModel>? Products { get; set; }
    }
}
