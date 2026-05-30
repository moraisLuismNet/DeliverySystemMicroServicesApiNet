using CartMicroServiceApiNet.Domain.Entities;

namespace CartMicroServiceApiNet.Domain.Interfaces
{
    public interface ICartRepository
    {
        Task<Cart?> GetById(int id);
        Task<Cart?> GetCartByUserEmail(string userEmail, bool onlyEnabled = true);
        Task<IEnumerable<Cart>> GetAll();
        Task Add(Cart entity);
        void Update(Cart entity);
        void Delete(Cart entity);
        Task Save();
        Task ClearCart(string userEmail);
    }
}
