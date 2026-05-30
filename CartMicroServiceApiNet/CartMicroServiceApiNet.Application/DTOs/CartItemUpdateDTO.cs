using System.ComponentModel.DataAnnotations;

namespace CartMicroServiceApiNet.Application.DTOs
{
    public class CartItemUpdateDTO
    {
        [Required(ErrorMessage = "Menu item ID is required")]
        public int MenuItemId { get; set; }

        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        public int Quantity { get; set; }
    }
}
