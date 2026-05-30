namespace NotificationMicroServiceApiNet.Application.DTOs
{
    public class WhatsAppMessageDTO
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int? OrderId { get; set; }
        public string Status { get; set; } = "Pending";
        public int RetryCount { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime? ScheduledAt { get; set; }
    }
}
