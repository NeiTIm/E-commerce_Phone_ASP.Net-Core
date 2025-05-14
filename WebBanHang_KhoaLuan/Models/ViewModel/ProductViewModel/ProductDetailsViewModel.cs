using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models.ViewModels
{
    public class ProductDetailsViewModel
    {
        public ProductModel ProductDetails { get; set; }
        //public CategoryModel CategoryDetails { get; set; }
        //public BrandModel BrandDetails { get; set; }
        //public IEnumerable<RatingModel> Ratings { get; set; }  // Danh sách đánh giá
        public string Comment { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Star { get; set; }  // Thêm thuộc tính sao để gán trong form
        public DateTime Time { get; set; }
        // Thông tin Video của sản phẩm
        public string VideoUrl { get; set; } // Video có thể là link (YouTube) hoặc file video tải lên
    }
}
