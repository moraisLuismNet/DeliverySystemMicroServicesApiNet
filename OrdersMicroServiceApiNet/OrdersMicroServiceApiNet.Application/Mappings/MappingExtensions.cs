using OrdersMicroServiceApiNet.Application.DTOs;
using OrdersMicroServiceApiNet.Domain.Entities;

namespace OrdersMicroServiceApiNet.Application.Mappings
{
    public static class MappingExtensions
    {
        public static OrderDTO ToDTO(this Order order)
        {
            if (order == null) return null!;
            return new OrderDTO
            {
                Id = order.Id,
                UserId = order.UserId,
                UserName = string.Empty,
                RestaurantId = order.RestaurantId,
                RestaurantName = order.RestaurantName,
                Status = order.Status,
                TotalAmount = order.TotalAmount,
                DeliveryAddress = order.DeliveryAddress,
                Reference = order.Reference,
                Origin = order.Origin,
                CreatedAt = order.CreatedAt,
                ConfirmedAt = order.ConfirmedAt,
                DeliveredAt = order.DeliveredAt,
                Items = order.Items?.Select(i => i.ToDTO()).ToList() ?? new List<OrderItemDTO>()
            };
        }

        public static OrderItemDTO ToDTO(this OrderItem item)
        {
            if (item == null) return null!;
            return new OrderItemDTO
            {
                Id = item.Id,
                OrderId = item.OrderId,
                MenuItemId = item.MenuItemId,
                MenuItemName = item.MenuItemName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                Subtotal = item.Quantity * item.UnitPrice
            };
        }
    }
}
