namespace PaymentMicroServiceApiNet.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body, string emailType, int? orderId = null);
    }
}
