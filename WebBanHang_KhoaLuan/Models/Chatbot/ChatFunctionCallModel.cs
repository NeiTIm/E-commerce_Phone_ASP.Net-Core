namespace WebBanHang_KhoaLuan.Models.Chatbot
{
    public class ChatFunctionCallModel
    {
        public string Intent { get; set; } // Ví dụ: "FindProductByPrice", "CheckWarranty"
        public Dictionary<string, string> Parameters { get; set; } = new();

    }

}
