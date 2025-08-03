using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RestSharp;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Momo;
using WebBanHang_KhoaLuan.Service.Momo.Stategy;

namespace WebBanHang_KhoaLuan.Service.Momo
{
    public class MomoService : IMomoService
    {
        private readonly IOptions<MomoOptionModel> _options;
        private readonly ISignatureStrategy _signatureStrategy;

        public MomoService(IOptions<MomoOptionModel> options, ISignatureStrategy signatureStrategy)
        {
            _options = options;
            _signatureStrategy = signatureStrategy;
        }

        public async Task<MomoCreatePaymentResponseModel> CreatePaymentMomo(OrderInfoModel model)
        {
            try
            {
                // Validate input
                if (model == null || model.Amount < 10000) // Tối thiểu 10,000 VND
                    throw new ArgumentException("Thông tin đơn hàng không hợp lệ");

                // Generate order info
                model.OrderId = DateTime.UtcNow.Ticks.ToString();
                model.OrderInfomation = $"Khách hàng: {model.FullName}. Nội dung: {model.OrderInfomation}";

                // Create raw signature data
                var rawHash = "accessKey=" + _options.Value.AccessKey +
                             "&amount=" + (long)model.Amount + // Ép kiểu sang long
                             "&extraData=" +
                             "&ipnUrl=" + _options.Value.NotifyUrl +
                             "&orderId=" + model.OrderId +
                             "&orderInfo=" + model.OrderInfomation +
                             "&partnerCode=" + _options.Value.PartnerCode +
                             "&redirectUrl=" + _options.Value.ReturnUrl +
                             "&requestId=" + model.OrderId +
                             "&requestType=" + _options.Value.RequestType;

                var signature = _signatureStrategy.ComputeSignature(rawHash, _options.Value.SecretKey);

                // Create request data
                var requestData = new
                {
                    partnerCode = _options.Value.PartnerCode,
                    partnerName = "Your Store Name", // Bắt buộc
                    storeId = "STORE001", // Bắt buộc
                    requestId = model.OrderId,
                    amount = (long)model.Amount, // Phải là số nguyên
                    orderId = model.OrderId,
                    orderInfo = model.OrderInfomation,
                    redirectUrl = _options.Value.ReturnUrl,
                    ipnUrl = _options.Value.NotifyUrl,
                    lang = "vi",
                    extraData = "",
                    requestType = _options.Value.RequestType, // "captureWallet"
                    signature = signature
                };

                // Send request
                var client = new RestClient(_options.Value.MomoApiUrl);
                var request = new RestRequest() { Method = Method.Post };
                request.AddHeader("Content-Type", "application/json; charset=UTF-8");
                request.AddParameter("application/json", JsonConvert.SerializeObject(requestData), ParameterType.RequestBody);

                var response = await client.ExecuteAsync(request);

                // Debug log
                Console.WriteLine($"MoMo Request: {JsonConvert.SerializeObject(requestData)}");
                Console.WriteLine($"MoMo Response: {response.Content}");

                // Handle response
                if (!response.IsSuccessful)
                {
                    throw new Exception($"MoMo API error: {response.StatusCode} - {response.ErrorMessage}");
                }

                if (string.IsNullOrEmpty(response.Content))
                {
                    throw new Exception("Empty response from MoMo API");
                }

                var result = JsonConvert.DeserializeObject<MomoCreatePaymentResponseModel>(response.Content);

                if (result == null || result.resultCode != 0) // Kiểm tra resultCode
                {
                    throw new Exception($"MoMo error {result?.resultCode}: {result?.message}");
                }

                if (string.IsNullOrEmpty(result.payUrl))
                {
                    throw new Exception("MoMo không trả về URL thanh toán");
                }

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MoMo payment error: {ex}");
                throw new Exception("Payment creation failed: " + ex.Message);
            }
        }

        public MomoExecuteResponseModel PaymentExecuteAsync(IQueryCollection collection)
        {
            try
            {
                return new MomoExecuteResponseModel()
                {
                    Amount = double.Parse(collection["amount"].ToString()),
                    OrderId = collection["orderId"].ToString(),
                    OrderInfo = collection["orderInfo"].ToString(),
                 
                };
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Invalid payment callback parameters: " + ex.Message);
            }
        }
    }
}