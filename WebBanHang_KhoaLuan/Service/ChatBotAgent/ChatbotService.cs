using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using OpenAI_API;
using OpenAI_API.Chat;
using System.Text;
using WebBanHang_KhoaLuan.Models.Chatbot;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Service.ChatBotAgent
{
    public class ChatbotService : IChatbotService
    {
        private readonly AppDbContext _context;
        private readonly OpenAIAPI _client;
        private readonly string _model;

        public ChatbotService(AppDbContext context, IOptions<OpenAISettings> options)
        {
            _context = context;
            var settings = options.Value;

            // OpenAIAPI constructor chỉ cần API Key
            _client = new OpenAIAPI(settings.ApiKey);
            _model = settings.Model; // ví dụ: "gpt-4"
        }

        public async Task<string> HandleUserMessageAsync(string message)
        {
            try
            {
                var intentModel = await ExtractIntentFromGPT(message);

                switch (intentModel.Intent)
                {
                    case "FindProductByPrice":
                        if (!intentModel.Parameters.TryGetValue("maxPrice", out var maxPriceStr))
                            return "Bạn cần nhập mức giá tối đa.";

                        if (!decimal.TryParse(maxPriceStr, out var max))
                            return "Giá không hợp lệ.";

                        var products = await _context.Products
                            .Where(p => p.Price <= max)
                            .ToListAsync();

                        if (!products.Any())
                            return "Không tìm thấy sản phẩm phù hợp.";

                        return string.Join("<br/>", products.Select(p => $"{p.Name} - {p.Price:N0} đ"));
                    case "FindBatteryStrongPhone":
                        var strongBatteryPhones = await _context.ProductBatteries
                            .Include(pb => pb.Product)
                            .Where(pb => pb.BatteryCapacity.Contains("5000") || pb.FastChargingSupport == true)
                            .Select(pb => pb.Product)
                            .Distinct()
                            .ToListAsync();

                        if (!strongBatteryPhones.Any())
                            return "Không tìm thấy sản phẩm có pin mạnh.";

                        return string.Join("<br/>", strongBatteryPhones.Select(p => $"{p.Name} - {p.Price:N0} đ"));

                    default:
                        return $"Không hiểu yêu cầu với Intent: {intentModel.Intent}";
                }
            }
            catch (Exception ex)
            {
                // Log ra console nếu có thể
                Console.WriteLine($"❌ [HandleUserMessageAsync] Lỗi: {ex.Message}");
                return "Đã xảy ra lỗi nội bộ khi xử lý tin nhắn.";
            }
        }


        private async Task<ChatFunctionCallModel> ExtractIntentFromGPT(string userMessage)
        {
            try
            {
                var promptBuilder = new StringBuilder();
                promptBuilder.AppendLine("Bạn là một trợ lý AI cho website bán điện thoại.");
                promptBuilder.AppendLine("Hãy phân tích câu hỏi của người dùng và trả về chuỗi JSON có dạng:");
                promptBuilder.AppendLine("{ \"Intent\": \"TênIntent\", \"Parameters\": { \"thamSo1\": \"giá trị\", ... } }");
                promptBuilder.AppendLine();
                promptBuilder.AppendLine("Một số ví dụ:");
                promptBuilder.AppendLine("\"Tôi muốn tìm điện thoại dưới 10 triệu\" => { \"Intent\": \"FindProductByPrice\", \"Parameters\": { \"maxPrice\": \"10000000\" } }");
                promptBuilder.AppendLine("\"Pin khỏe, xài lâu\" => { \"Intent\": \"FindBatteryStrongPhone\" }");
                promptBuilder.AppendLine("\"Điện thoại pin 5000\" => { \"Intent\": \"FindBatteryStrongPhone\" }");
                promptBuilder.AppendLine("\"Tôi muốn điện thoại có pin trâu\" => { \"Intent\": \"FindBatteryStrongPhone\" }");
                promptBuilder.AppendLine();
                promptBuilder.AppendLine($"Câu hỏi: \"{userMessage}\"");
                promptBuilder.AppendLine("Hãy trả về JSON phù hợp.");


                var prompt = promptBuilder.ToString();

                var messages = new List<ChatMessage>
        {
            new ChatMessage(ChatMessageRole.User, prompt)
        };

                var chatRequest = new ChatRequest
                {
                    Model = _model ?? "gpt-3.5-turbo", // fallback nếu _model null
                    Messages = messages
                };

                var result = await _client.Chat.CreateChatCompletionAsync(chatRequest);

                var json = result.Choices.FirstOrDefault()?.Message?.Content;

                if (string.IsNullOrWhiteSpace(json))
                    throw new Exception("GPT trả về rỗng hoặc không hợp lệ.");

                return JsonConvert.DeserializeObject<ChatFunctionCallModel>(json)
                       ?? throw new Exception("Không parse được JSON từ GPT.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ [ExtractIntentFromGPT] Lỗi: {ex.Message}");
                return new ChatFunctionCallModel
                {
                    Intent = "Unknown",
                    Parameters = new Dictionary<string, string> { { "error", ex.Message } }
                };
            }
        }


    }
}
