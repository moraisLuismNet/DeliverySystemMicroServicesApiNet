using PaymentMicroServiceApiNet.Application.DTOs;

namespace PaymentMicroServiceApiNet.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDTO?> GetOrderById(int orderId);
        Task<bool> UpdateOrderStatus(int orderId, string status);
    }
}
