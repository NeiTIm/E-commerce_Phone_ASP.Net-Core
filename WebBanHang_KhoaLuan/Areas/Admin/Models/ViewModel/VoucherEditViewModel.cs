using WebBanHang_KhoaLuan.Models;

namespace WebBanHang_KhoaLuan.Areas.Admin.Models.ViewModel
{
    public class VoucherEditViewModel
    {
        public VoucherModel Voucher { get; set; }

        // Danh sách sản phẩm để chọn (checkbox)
        public List<ProductModel> AllProducts { get; set; }

        // Id các sản phẩm đã được chọn áp dụng voucher
        public List<int>? SelectedProductIds { get; set; }
    }

}
