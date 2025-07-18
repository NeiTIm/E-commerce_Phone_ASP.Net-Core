namespace WebBanHang_KhoaLuan.Models
{
    public class ProductRecommendation
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public double PredictedRating { get; set; }

        // Các thông tin mở rộng:
        public string ImageUrl { get; set; }      // URL ảnh sản phẩm
        public string Description { get; set; }   // Mô tả ngắn
        public decimal Price { get; set; }        // Giá bán
        public string Brand { get; set; }         // Thương hiệu
    }
}
