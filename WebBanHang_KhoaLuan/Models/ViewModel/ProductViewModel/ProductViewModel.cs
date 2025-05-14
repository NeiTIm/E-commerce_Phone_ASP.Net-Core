namespace WebBanHang_KhoaLuan.Models.ViewModel.ProductViewModel
{
    public class ProductViewModel
    {
        public List<ProductModel> Products { get; set; }
        public List<ProductVariantModel> ProductVariants { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
    }

}
