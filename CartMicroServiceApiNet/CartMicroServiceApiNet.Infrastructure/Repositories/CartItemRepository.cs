using CartMicroServiceApiNet.Domain.Entities;
using CartMicroServiceApiNet.Domain.Interfaces;
using CartMicroServiceApiNet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CartMicroServiceApiNet.Infrastructure.Repositories
{
    public class CartItemRepository : ICartItemRepository
    {
        private readonly CartContext _context;

        public CartItemRepository(CartContext context)
        {
            _context = context;
        }

        public async Task<CartItem?> GetById(int id)
        {
            return await _context.CartItems.FindAsync(id);
        }

        public async Task Add(CartItem entity)
        {
            await _context.CartItems.AddAsync(entity);
        }

        public void Update(CartItem entity)
        {
            _context.CartItems.Update(entity);
        }

        public void Delete(CartItem entity)
        {
            _context.CartItems.Remove(entity);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CartItem>> GetByCartId(int cartId)
        {
            return await _context.CartItems
                .Where(ci => ci.CartId == cartId)
                .ToListAsync();
        }

        public async Task<CartItem?> GetByCartAndMenuItem(int cartId, int menuItemId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.CartId == cartId && ci.MenuItemId == menuItemId);
        }
    }
}
