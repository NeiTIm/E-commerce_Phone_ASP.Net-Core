namespace WebBanHang_KhoaLuan.Service.Emails
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email,string subject,string message);//ham gui mail

    }
}
