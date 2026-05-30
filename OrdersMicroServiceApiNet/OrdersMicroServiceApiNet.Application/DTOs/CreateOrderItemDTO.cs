using System.ComponentModel.DataAnnotations;

namespace OrdersMicroServiceApiNet.Application.DTOs
{
    public class CreateOrderItemDTO
    {
        [Required]
        public int MenuItemId { get; set; }

        [Required]
        public string MenuItemName { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }
    }
}
