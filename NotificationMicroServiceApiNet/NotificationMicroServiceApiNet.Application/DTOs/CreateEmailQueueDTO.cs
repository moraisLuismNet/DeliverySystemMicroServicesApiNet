using System.ComponentModel.DataAnnotations;

namespace NotificationMicroServiceApiNet.Application.DTOs
{
    public class CreateEmailQueueDTO
    {
        [Required]
        [EmailAddress]
        public required string ToEmail { get; set; }

        [Required]
        public required string Subject { get; set; }

        [Required]
        public required string Body { get; set; }

        public DateTime? ScheduledSendTime { get; set; }
    }
}
