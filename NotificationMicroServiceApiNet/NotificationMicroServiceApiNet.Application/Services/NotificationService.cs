using Microsoft.Extensions.Logging;
using NotificationMicroServiceApiNet.Application.DTOs;
using NotificationMicroServiceApiNet.Application.Interfaces;
using NotificationMicroServiceApiNet.Application.Mappings;
using NotificationMicroServiceApiNet.Domain.Entities;
using NotificationMicroServiceApiNet.Domain.Enums;
using NotificationMicroServiceApiNet.Domain.Interfaces;

namespace NotificationMicroServiceApiNet.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationQueueRepository _repository;
        private readonly IWhatsAppProvider _whatsAppProvider;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            INotificationQueueRepository repository,
            IWhatsAppProvider whatsAppProvider,
            ILogger<NotificationService> logger)
        {
            _repository = repository;
            _whatsAppProvider = whatsAppProvider;
            _logger = logger;
        }

        public async Task<IEnumerable<WhatsAppMessageDTO>> GetAll()
        {
            var notifications = await _repository.GetAllAsync();
            return notifications.Select(n => n.ToDTO());
        }

        public async Task<IEnumerable<WhatsAppMessageDTO>> GetScheduledReady()
        {
            var notifications = await _repository.GetScheduledReadyAsync(100);
            return notifications.Select(n => n.ToDTO());
        }

        public async Task Schedule(CreateNotificationDTO dto)
        {
            var customerName = dto.CustomerName ?? "Customer";
            var message = dto.Message ?? $"Hello {customerName}, your order #{dto.OrderId} has arrived. Enjoy your meal!";

            var notification = new NotificationQueue
            {
                PhoneNumber = dto.PhoneNumber,
                Message = message,
                OrderId = dto.OrderId,
                Status = QueueStatus.Pending,
                ScheduledAt = dto.ScheduledAt ?? DateTime.UtcNow.AddMinutes(10),
                CreatedAt = DateTime.UtcNow,
                ErrorMessage = string.Empty
            };

            await _repository.AddAsync(notification);
            await _repository.SaveChangesAsync();
            _logger.LogInformation("WhatsApp notification scheduled for {PhoneNumber}", dto.PhoneNumber);
        }

        public async Task ProcessPending()
        {
            var pendingNotifications = await _repository.GetScheduledReadyAsync();

            foreach (var notification in pendingNotifications)
            {
                try
                {
                    await _whatsAppProvider.SendTextAsync(notification.PhoneNumber, notification.Message);
                    notification.Status = QueueStatus.Sent;
                    notification.SentAt = DateTime.UtcNow;
                    notification.ErrorMessage = string.Empty;
                    _logger.LogInformation("WhatsApp sent to {PhoneNumber}", notification.PhoneNumber);
                }
                catch (Exception ex)
                {
                    notification.RetryCount++;
                    notification.ErrorMessage = $"Failed at {DateTime.UtcNow}: {ex.Message}";
                    if (notification.RetryCount >= 3)
                    {
                        notification.Status = QueueStatus.Failed;
                    }
                    _logger.LogError(ex, "Error sending WhatsApp to {PhoneNumber}", notification.PhoneNumber);
                }
            }

            await _repository.SaveChangesAsync();
        }
    }
}
