using System.ComponentModel.DataAnnotations;

namespace PaymentMicroServiceApiNet.Application.DTOs
{
    public class CreateCheckoutSessionDTO
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        public string Currency { get; set; } = "usd";
    }
}
