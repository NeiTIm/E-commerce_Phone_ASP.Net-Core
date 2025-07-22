using WebBanHang_KhoaLuan.Models.VnPay;

namespace WebBanHang_KhoaLuan.Service.VnPay
{
    public interface IVnPayService
    {
        string CreatePaymentUrl(PaymentInformationModel model, HttpContext context);
        PaymentResponseModel PaymentExecute(IQueryCollection collections);

    }
}
