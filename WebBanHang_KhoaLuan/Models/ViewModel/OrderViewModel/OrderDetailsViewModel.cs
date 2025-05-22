using WebBanHang_KhoaLuan.Models.WebBanHang_KhoaLuan.Models;

namespace WebBanHang_KhoaLuan.Models.ViewModel.OrderViewModel
{
    public class OrderDetailsViewModel
    {
        public OrderModel Order { get; set; }
        public List<OrderDetailModel> OrderDetails { get; set; }
    }
}
