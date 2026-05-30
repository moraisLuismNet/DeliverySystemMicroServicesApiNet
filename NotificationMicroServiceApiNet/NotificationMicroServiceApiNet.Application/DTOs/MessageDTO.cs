namespace NotificationMicroServiceApiNet.Application.DTOs
{
    public class MessageDTO
    {
        public int Id { get; set; }
        public required string Type { get; set; }

        public string? ToEmail { get; set; }
        public string? Subject { get; set; }
        public string? Body { get; set; }

        public string? PhoneNumber { get; set; }
        public int? OrderId { get; set; }

        public string Status { get; set; } = "Pending";
        public int RetryCount { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime? ScheduledAt { get; set; }
    }
}
