using CartMicroServiceApiNet.Application.DTOs;
using CartMicroServiceApiNet.Domain.Entities;

namespace CartMicroServiceApiNet.Application.Mappings
{
    public static class MappingExtensions
    {
        public static CartDTO ToDTO(this Cart cart)
        {
            if (cart == null) return null!;
            return new CartDTO
            {
                Id = cart.Id,
                UserEmail = cart.UserEmail,
                TotalPrice = cart.TotalPrice,
                Enabled = cart.Enabled,
                CreatedAt = cart.CreatedAt,
                Items = cart.Items?.Select(i => i.ToDTO()).ToList() ?? new List<CartItemDTO>()
            };
        }

        public static CartItemDTO ToDTO(this CartItem item)
        {
            if (item == null) return null!;
            return new CartItemDTO
            {
                Id = item.Id,
                CartId = item.CartId,
                MenuItemId = item.MenuItemId,
                MenuItemName = item.MenuItemName ?? string.Empty,
                ImageUrl = item.ImageUrl,
                Stock = item.Stock,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                Subtotal = item.Quantity * item.UnitPrice
            };
        }
    }
}
