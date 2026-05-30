using NotificationMicroServiceApiNet.Domain.Common;
using NotificationMicroServiceApiNet.Domain.Enums;

namespace NotificationMicroServiceApiNet.Domain.Entities
{
    public class EmailQueue : BaseEntity
    {
        public string ToEmail { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public QueueStatus Status { get; set; } = QueueStatus.Pending;
        public int RetryCount { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public DateTime? SentAt { get; set; }
        public DateTime? ScheduledSendTime { get; set; }
    }
}
