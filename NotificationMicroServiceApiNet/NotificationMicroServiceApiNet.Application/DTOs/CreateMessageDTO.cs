using System.ComponentModel.DataAnnotations;

namespace NotificationMicroServiceApiNet.Application.DTOs
{
    public class CreateMessageDTO
    {
        [Required]
        public required string Type { get; set; }

        [EmailAddress]
        public string? ToEmail { get; set; }
        public string? Subject { get; set; }
        public string? Body { get; set; }

        public string? PhoneNumber { get; set; }
        public int? OrderId { get; set; }
        public string? CustomerName { get; set; }

        public DateTime? ScheduledAt { get; set; }
    }
}
