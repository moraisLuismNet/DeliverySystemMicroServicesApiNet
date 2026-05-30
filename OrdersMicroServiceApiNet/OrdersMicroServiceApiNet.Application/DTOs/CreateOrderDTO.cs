using System.ComponentModel.DataAnnotations;

namespace OrdersMicroServiceApiNet.Application.DTOs
{
    public class CreateOrderDTO
    {
        public int RestaurantId { get; set; }

        public string RestaurantName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "DeliveryAddress cannot exceed 500 characters")]
        public string? DeliveryAddress { get; set; }

        public string? Reference { get; set; }

        public string? Origin { get; set; }

        public List<CreateOrderItemDTO> Items { get; set; } = new List<CreateOrderItemDTO>();
    }
}
