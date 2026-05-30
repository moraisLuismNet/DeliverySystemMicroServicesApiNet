using NotificationMicroServiceApiNet.Domain.Entities;

namespace NotificationMicroServiceApiNet.Domain.Interfaces
{
    public interface IEmailQueueRepository
    {
        Task<IEnumerable<EmailQueue>> GetAllAsync();
        Task<IEnumerable<EmailQueue>> GetPendingAsync(int maxCount = 10);
        Task<EmailQueue?> GetByIdAsync(int id);
        Task AddAsync(EmailQueue emailQueue);
        Task UpdateAsync(EmailQueue emailQueue);
        Task DeleteAsync(EmailQueue emailQueue);
        Task SaveChangesAsync();
    }
}
