using CartMicroServiceApiNet.Domain.Entities;
using CartMicroServiceApiNet.Domain.Interfaces;
using CartMicroServiceApiNet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CartMicroServiceApiNet.Infrastructure.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly CartContext _context;

        public CartRepository(CartContext context)
        {
            _context = context;
        }

        public async Task<Cart?> GetById(int id)
        {
            return await _context.Carts.FindAsync(id);
        }

        public async Task Add(Cart entity)
        {
            await _context.Carts.AddAsync(entity);
        }

        public void Update(Cart entity)
        {
            _context.Carts.Update(entity);
        }

        public void Delete(Cart entity)
        {
            _context.Carts.Remove(entity);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<Cart?> GetCartByUserEmail(string userEmail, bool onlyEnabled = true)
        {
            var query = _context.Carts
                .Include(c => c.Items)
                .Where(c => c.UserEmail == userEmail);

            if (onlyEnabled)
            {
                query = query.Where(c => c.Enabled);
            }

            return await query.FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Cart>> GetAll()
        {
            return await _context.Carts
                .Include(c => c.Items)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task ClearCart(string userEmail)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserEmail == userEmail);

            if (cart != null)
            {
                if (cart.Items.Any())
                {
                    _context.CartItems.RemoveRange(cart.Items);
                }
                cart.TotalPrice = 0;
                cart.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }
    }
}
