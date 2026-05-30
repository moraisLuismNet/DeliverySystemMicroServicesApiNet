using System.ComponentModel.DataAnnotations;

namespace NotificationMicroServiceApiNet.Application.DTOs
{
    public class CreateNotificationDTO
    {
        public int? OrderId { get; set; }

        [Required]
        public required string PhoneNumber { get; set; }

        public string? CustomerName { get; set; }

        public string? Message { get; set; }

        public DateTime? ScheduledAt { get; set; }
    }
}
