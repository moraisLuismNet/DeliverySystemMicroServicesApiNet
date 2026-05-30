using OrdersMicroServiceApiNet.Domain.Entities;

namespace OrdersMicroServiceApiNet.Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetById(int id);
        Task<IEnumerable<Order>> GetByUserId(string userId);
        Task<IEnumerable<Order>> GetAll();
        Task<IEnumerable<Order>> GetByStatus(string status);
        Task Add(Order entity);
        void Update(Order entity);
        void Delete(Order entity);
        Task Save();
    }
}
