namespace WebBanHang_KhoaLuan.Models.ViewModel.ProductViewModel
{
    public class ProductViewHistoryViewModel
    {
        public ProductModel Product { get; set; }  // Thông tin sản phẩm
        public IEnumerable<ProductViewHistoryModel> ViewHistories { get; set; }  // Lịch sử xem sản phẩm
    }
}
