namespace WebBanHang_KhoaLuan.Models.ViewModel.ProductViewModel
{
    public class ProductFilterViewModel
    {
        public List<int>? BrandIDs { get; set; }
        public List<int>? CategoryIDs { get; set; }

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public bool? OnlyInStock { get; set; }

        // Có thể thêm các yếu tố khác như RAM, tính năng đặc biệt, hiệu năng...
        public List<string>? SpecialFeatures { get; set; }

    }

}
