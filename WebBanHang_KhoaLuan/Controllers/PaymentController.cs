using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.VnPay;
using WebBanHang_KhoaLuan.Service.Momo;
using WebBanHang_KhoaLuan.Service.VnPay;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class PaymentController : Controller
    {
        private IMomoService _momoService;
        private readonly IVnPayService _vnPayService;
        public PaymentController(IVnPayService vnPayService, IMomoService momoService)
        {
            _momoService = momoService;
            _vnPayService = vnPayService;
        }
        [HttpPost]
        public async Task<IActionResult> CreatePaymentMomo(OrderInfoModel model)
        {
            var response = await _momoService.CreatePaymentMomo(model);
            return Redirect(response.payUrl);
        }

        [HttpGet]
        public IActionResult PaymentCallBack()
        {
            var response = _momoService.PaymentExecuteAsync(HttpContext.Request.Query);
            return View(response);
        }

        [HttpPost]
        public IActionResult CreatePaymentUrlVnpay(PaymentInformationModel model)
        {
            //HttpContext.Session.SetString("PhoneNumber", model.PhoneNumber ?? "Chưa cung cấp");
            //if (string.IsNullOrEmpty(model.FullAddress))
            //{
            //    return BadRequest("Địa chỉ không được để trống.");
            //}

            //HttpContext.Session.SetString("Address", model.FullAddress);


            var url = _vnPayService.CreatePaymentUrl(model, HttpContext);

            return Redirect(url);
        }
       

    }
}
