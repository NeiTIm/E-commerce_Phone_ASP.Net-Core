namespace WebBanHang_KhoaLuan.Service.ChatBotAgent
{
    public interface IChatbotService
    {
        Task<string> HandleUserMessageAsync(string message);
    }

}
