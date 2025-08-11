//using Microsoft.AspNetCore.Mvc;
//using System.Net.Http;
//using System.Text;
//using System.Text.Json;
//using WebBanHang_KhoaLuan.Service.ChatBotAgent;

//namespace WebBanHang_KhoaLuan.Controllers
//{
//    //[Route("api/chat")]
//    //[ApiController]
//    //public class ChatBotAgentController : Controller
//    //{
//    //    private readonly IChatbotService _chatbotService;

//    //    public ChatBotAgentController(IChatbotService chatbotService)
//    //    {
//    //        _chatbotService = chatbotService;
//    //    }

//    //    [HttpGet("ask")]
//    //    public async Task<IActionResult> Ask([FromQuery] string message)
//    //    {
//    //        try
//    //        {
//    //            var reply = await _chatbotService.HandleUserMessageAsync(message);
//    //            return Ok(new { reply });
//    //        }
//    //        catch (Exception ex)
//    //        {
//    //            // Ghi log ra console hoặc file
//    //            Console.WriteLine($"❌ Lỗi xử lý chatbot: {ex.Message}");
//    //            return StatusCode(500, new { error = "Lỗi máy chủ khi xử lý chatbot." });
//    //        }
//    //    }

//    //}
//    public class ChatBotAgentController : Controller
//    {
//        private readonly ChatbotApiService _chatbotApiService;
//        private readonly HttpClient _httpClient;

//        public ChatBotAgentController(ChatbotApiService chatbotApiService, IHttpClientFactory httpClientFactory)
//        {
//            _chatbotApiService = chatbotApiService;
//            _httpClient = httpClientFactory.CreateClient();
//        }

//        [HttpGet]
//        public IActionResult SendToChatbot()
//        {
//            return View();
//        }
//        [HttpPost]
//        public async Task<IActionResult> AskBot([FromBody] ChatMessage message)
//        {
//            var content = new StringContent(
//                JsonSerializer.Serialize(new { message = message.Text }),
//                Encoding.UTF8,
//            "application/json");

//            var response = await _httpClient.PostAsync("http://localhost:5000/chat", content);

//            if (!response.IsSuccessStatusCode)
//                return BadRequest("Không thể kết nối đến ChatBot");

//            var result = await response.Content.ReadAsStringAsync();
//            return Content(result, "application/json");
//        }
//    }

//    public class ChatMessage
//    {
//        public string Text { get; set; }
//    }
      
//}


