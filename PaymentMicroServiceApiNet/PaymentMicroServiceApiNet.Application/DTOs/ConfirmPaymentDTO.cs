using System.ComponentModel.DataAnnotations;

namespace PaymentMicroServiceApiNet.Application.DTOs
{
    public class ConfirmPaymentDTO
    {
        [Required]
        public string SessionId { get; set; } = string.Empty;
    }
}
