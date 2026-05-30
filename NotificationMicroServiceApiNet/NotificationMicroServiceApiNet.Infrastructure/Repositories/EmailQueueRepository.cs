using Microsoft.EntityFrameworkCore;
using NotificationMicroServiceApiNet.Domain.Entities;
using NotificationMicroServiceApiNet.Domain.Enums;
using NotificationMicroServiceApiNet.Domain.Interfaces;
using NotificationMicroServiceApiNet.Infrastructure.Data;

namespace NotificationMicroServiceApiNet.Infrastructure.Repositories
{
    public class EmailQueueRepository : IEmailQueueRepository
    {
        private readonly NotificationContext _context;

        public EmailQueueRepository(NotificationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmailQueue>> GetAllAsync()
        {
            return await _context.EmailQueues
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<EmailQueue>> GetPendingAsync(int maxCount = 10)
        {
            return await _context.EmailQueues
                .Where(e => e.Status == QueueStatus.Pending
                    && (!e.ScheduledSendTime.HasValue || e.ScheduledSendTime.Value <= DateTime.UtcNow))
                .OrderBy(e => e.CreatedAt)
                .Take(maxCount)
                .ToListAsync();
        }

        public async Task<EmailQueue?> GetByIdAsync(int id)
        {
            return await _context.EmailQueues.FindAsync(id);
        }

        public async Task AddAsync(EmailQueue emailQueue)
        {
            await _context.EmailQueues.AddAsync(emailQueue);
        }

        public Task UpdateAsync(EmailQueue emailQueue)
        {
            _context.EmailQueues.Update(emailQueue);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(EmailQueue emailQueue)
        {
            _context.EmailQueues.Remove(emailQueue);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
