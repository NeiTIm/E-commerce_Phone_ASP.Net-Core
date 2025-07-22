using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebBanHang_KhoaLuan.Models.VnPay;
using WebBanHang_KhoaLuan.Service.VnPay;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class PaymentController : Controller
    {
        
        private readonly IVnPayService _vnPayService;
        public PaymentController(IVnPayService vnPayService)
        {

            _vnPayService = vnPayService;
        }
        [HttpPost]
        public IActionResult CreatePaymentUrlVnpay(PaymentInformationModel model)
        {
            HttpContext.Session.SetString("PhoneNumber", model.PhoneNumber ?? "Chưa cung cấp");
            if (string.IsNullOrEmpty(model.FullAddress))
            {
                return BadRequest("Địa chỉ không được để trống.");
            }

            HttpContext.Session.SetString("Address", model.FullAddress);


            var url = _vnPayService.CreatePaymentUrl(model, HttpContext);

            return Redirect(url);
        }
       

    }
}
