namespace NotificationMicroServiceApiNet.Domain.Interfaces
{
    public interface IWhatsAppProvider
    {
        Task SendTextAsync(string phoneNumber, string message);
    }
}
