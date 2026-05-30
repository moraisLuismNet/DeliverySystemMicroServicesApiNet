using System.ComponentModel.DataAnnotations;

namespace CartMicroServiceApiNet.Application.DTOs
{
    public class CheckoutRequestDTO
    {
        public int RestaurantId { get; set; }

        public string? DeliveryAddress { get; set; }

        public string? Reference { get; set; }

        public string? Origin { get; set; }
    }
}
