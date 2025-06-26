using WebBanHang_KhoaLuan.Models;

namespace WebBanHang_KhoaLuan.Areas.Admin.Repository.State
{
    public interface IOrderState
    {
        void Handle(OrderModel order);
        string GetStatusMessage();
    }

}
