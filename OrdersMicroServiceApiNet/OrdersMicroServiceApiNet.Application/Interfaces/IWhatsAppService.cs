namespace OrdersMicroServiceApiNet.Application.Interfaces
{
    public interface IWhatsAppService
    {
        Task SendOrderNotificationAsync(string phoneNumber, int orderId, string customerName, DateTime? scheduledAt = null);
    }
}
