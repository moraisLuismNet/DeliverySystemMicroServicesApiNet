using OrdersMicroServiceApiNet.Domain.Entities;

namespace OrdersMicroServiceApiNet.Domain.Interfaces
{
    public interface IOrderItemRepository
    {
        Task<OrderItem?> GetById(int id);
        Task<IEnumerable<OrderItem>> GetByOrderId(int orderId);
        Task Add(OrderItem entity);
        void Update(OrderItem entity);
        void Delete(OrderItem entity);
        Task Save();
    }
}
