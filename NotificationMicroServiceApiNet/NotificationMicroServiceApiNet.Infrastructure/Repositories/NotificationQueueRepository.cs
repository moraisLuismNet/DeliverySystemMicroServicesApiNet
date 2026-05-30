using Microsoft.EntityFrameworkCore;
using NotificationMicroServiceApiNet.Domain.Entities;
using NotificationMicroServiceApiNet.Domain.Enums;
using NotificationMicroServiceApiNet.Domain.Interfaces;
using NotificationMicroServiceApiNet.Infrastructure.Data;

namespace NotificationMicroServiceApiNet.Infrastructure.Repositories
{
    public class NotificationQueueRepository : INotificationQueueRepository
    {
        private readonly NotificationContext _context;

        public NotificationQueueRepository(NotificationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<NotificationQueue>> GetAllAsync()
        {
            return await _context.NotificationQueues
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<NotificationQueue>> GetScheduledReadyAsync(int maxCount = 10)
        {
            return await _context.NotificationQueues
                .Where(n => n.Status == QueueStatus.Pending
                    && (!n.ScheduledAt.HasValue || n.ScheduledAt.Value <= DateTime.UtcNow))
                .OrderBy(n => n.CreatedAt)
                .Take(maxCount)
                .ToListAsync();
        }

        public async Task<NotificationQueue?> GetByIdAsync(int id)
        {
            return await _context.NotificationQueues.FindAsync(id);
        }

        public async Task AddAsync(NotificationQueue notification)
        {
            await _context.NotificationQueues.AddAsync(notification);
        }

        public Task UpdateAsync(NotificationQueue notification)
        {
            _context.NotificationQueues.Update(notification);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(NotificationQueue notification)
        {
            _context.NotificationQueues.Remove(notification);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
