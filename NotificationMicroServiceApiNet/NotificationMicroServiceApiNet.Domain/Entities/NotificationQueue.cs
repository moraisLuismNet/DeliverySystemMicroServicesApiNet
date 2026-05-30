using NotificationMicroServiceApiNet.Domain.Common;
using NotificationMicroServiceApiNet.Domain.Enums;

namespace NotificationMicroServiceApiNet.Domain.Entities
{
    public class NotificationQueue : BaseEntity
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int? OrderId { get; set; }
        public QueueStatus Status { get; set; } = QueueStatus.Pending;
        public int RetryCount { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public DateTime? SentAt { get; set; }
        public DateTime? ScheduledAt { get; set; }
    }
}
