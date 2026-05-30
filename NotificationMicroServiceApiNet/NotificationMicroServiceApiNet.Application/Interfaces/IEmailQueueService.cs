using NotificationMicroServiceApiNet.Application.DTOs;

namespace NotificationMicroServiceApiNet.Application.Interfaces
{
    public interface IEmailQueueService
    {
        Task<IEnumerable<EmailMessageDTO>> GetAll();
        Task<IEnumerable<EmailMessageDTO>> GetPending();
        Task Enqueue(CreateEmailQueueDTO dto);
        Task ProcessPending();
    }
}
