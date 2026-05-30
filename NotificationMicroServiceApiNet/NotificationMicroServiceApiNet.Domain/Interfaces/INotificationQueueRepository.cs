using NotificationMicroServiceApiNet.Domain.Entities;

namespace NotificationMicroServiceApiNet.Domain.Interfaces
{
    public interface INotificationQueueRepository
    {
        Task<IEnumerable<NotificationQueue>> GetAllAsync();
        Task<IEnumerable<NotificationQueue>> GetScheduledReadyAsync(int maxCount = 10);
        Task<NotificationQueue?> GetByIdAsync(int id);
        Task AddAsync(NotificationQueue notification);
        Task UpdateAsync(NotificationQueue notification);
        Task DeleteAsync(NotificationQueue notification);
        Task SaveChangesAsync();
    }
}
