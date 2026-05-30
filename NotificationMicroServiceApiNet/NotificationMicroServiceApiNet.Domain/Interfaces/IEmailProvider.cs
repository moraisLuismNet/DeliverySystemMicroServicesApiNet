namespace NotificationMicroServiceApiNet.Domain.Interfaces
{
    public interface IEmailProvider
    {
        Task SendEmailAsync(string to, string subject, string body);
    }
}
