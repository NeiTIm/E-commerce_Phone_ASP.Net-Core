namespace WebBanHang_KhoaLuan.Models.ViewModel.ProductViewModel
{
    public class ProductPagingViewModel
    {
        public List<ProductModel> Products { get; set; }
        public int PageIndex { get; set; }
        public int TotalPages { get; set; }
        public string SortOrder { get; set; }
        public string Keyword { get; set; }
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
    }

}
