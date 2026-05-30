using CartMicroServiceApiNet.Domain.Entities;

namespace CartMicroServiceApiNet.Domain.Interfaces
{
    public interface ICartItemRepository
    {
        Task<CartItem?> GetById(int id);
        Task<IEnumerable<CartItem>> GetByCartId(int cartId);
        Task<CartItem?> GetByCartAndMenuItem(int cartId, int menuItemId);
        Task Add(CartItem entity);
        void Update(CartItem entity);
        void Delete(CartItem entity);
        Task Save();
    }
}
