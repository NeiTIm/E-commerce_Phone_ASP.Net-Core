using System.Text;
using System.Text.Json;

namespace WebBanHang_KhoaLuan.Service.ChatBotAgent
{
    public class ChatbotApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl = "http://localhost:8000/chat"; // hoặc địa chỉ host FastAPI thật

        public ChatbotApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> SendMessageToChatbotAsync(string message)
        {
            var payload = new { message = message };  // 👈 phải là \"message\" đúng theo Python
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_apiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                var responseStream = await response.Content.ReadAsStreamAsync();
                var responseJson = await JsonSerializer.DeserializeAsync<ChatbotResponse>(responseStream);
                return responseJson?.response ?? "Chatbot không trả lời.";
            }
            else
            {
                return $"Lỗi kết nối API: {response.StatusCode}";
            }
        }

        private class ChatbotResponse
        {
            public string response { get; set; }
        }
    }
}
