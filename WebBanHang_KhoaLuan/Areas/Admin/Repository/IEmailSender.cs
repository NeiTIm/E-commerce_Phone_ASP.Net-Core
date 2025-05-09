namespace Demo_Lan_3.Areas.Admin.Repository
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email,string subject,string message);//ham gui mail

    }
}
