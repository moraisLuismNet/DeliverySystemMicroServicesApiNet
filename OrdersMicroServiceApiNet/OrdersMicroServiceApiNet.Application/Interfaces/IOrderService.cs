using OrdersMicroServiceApiNet.Application.DTOs;

namespace OrdersMicroServiceApiNet.Application.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDTO>?> GetAll();
        Task<IEnumerable<OrderDTO>?> GetByUser(string userEmail);
        Task<OrderDTO?> GetById(int orderId);
        Task<OrderDTO?> Create(string userEmail, CreateOrderDTO dto);
        Task<OrderDTO?> Confirm(int orderId);
        Task<OrderDTO?> UpdateStatus(int orderId, string status);
        Task<OrderDTO?> Cancel(int orderId);
        Task<OrderDTO?> Pay(int orderId);
    }
}
