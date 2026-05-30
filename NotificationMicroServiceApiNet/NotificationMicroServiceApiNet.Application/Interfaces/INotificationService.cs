using NotificationMicroServiceApiNet.Application.DTOs;

namespace NotificationMicroServiceApiNet.Application.Interfaces
{
    public interface INotificationService
    {
        Task<IEnumerable<WhatsAppMessageDTO>> GetAll();
        Task<IEnumerable<WhatsAppMessageDTO>> GetScheduledReady();
        Task Schedule(CreateNotificationDTO dto);
        Task ProcessPending();
    }
}
