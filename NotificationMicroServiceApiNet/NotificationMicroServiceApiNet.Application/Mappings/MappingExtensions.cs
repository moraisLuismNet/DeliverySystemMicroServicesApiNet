using NotificationMicroServiceApiNet.Application.DTOs;
using NotificationMicroServiceApiNet.Domain.Entities;

namespace NotificationMicroServiceApiNet.Application.Mappings
{
    public static class MappingExtensions
    {
        public static EmailMessageDTO ToDTO(this EmailQueue emailQueue)
        {
            return new EmailMessageDTO
            {
                Id = emailQueue.Id,
                ToEmail = emailQueue.ToEmail,
                Subject = emailQueue.Subject,
                Body = emailQueue.Body,
                Status = emailQueue.Status.ToString(),
                RetryCount = emailQueue.RetryCount,
                ErrorMessage = emailQueue.ErrorMessage,
                CreatedAt = emailQueue.CreatedAt,
                SentAt = emailQueue.SentAt
            };
        }

        public static WhatsAppMessageDTO ToDTO(this NotificationQueue notificationQueue)
        {
            return new WhatsAppMessageDTO
            {
                Id = notificationQueue.Id,
                PhoneNumber = notificationQueue.PhoneNumber,
                Message = notificationQueue.Message,
                OrderId = notificationQueue.OrderId,
                Status = notificationQueue.Status.ToString(),
                RetryCount = notificationQueue.RetryCount,
                ErrorMessage = notificationQueue.ErrorMessage,
                CreatedAt = notificationQueue.CreatedAt,
                SentAt = notificationQueue.SentAt,
                ScheduledAt = notificationQueue.ScheduledAt
            };
        }
    }
}
