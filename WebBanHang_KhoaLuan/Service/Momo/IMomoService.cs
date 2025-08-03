

using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Momo;

namespace WebBanHang_KhoaLuan.Service.Momo
{
    public interface IMomoService
    {
        Task<MomoCreatePaymentResponseModel> CreatePaymentMomo(OrderInfoModel model);
        MomoExecuteResponseModel PaymentExecuteAsync(IQueryCollection collection);
    }
}
