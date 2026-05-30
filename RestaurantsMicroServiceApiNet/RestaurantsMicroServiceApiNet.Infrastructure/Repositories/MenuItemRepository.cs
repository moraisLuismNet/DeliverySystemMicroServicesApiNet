using Microsoft.EntityFrameworkCore;
using RestaurantsMicroServiceApiNet.Domain.Entities;
using RestaurantsMicroServiceApiNet.Domain.Interfaces;
using RestaurantsMicroServiceApiNet.Infrastructure.Data;

namespace RestaurantsMicroServiceApiNet.Infrastructure.Repositories
{
    public class MenuItemRepository : IMenuItemRepository
    {
        private readonly RestaurantsContext _context;

        public MenuItemRepository(RestaurantsContext context)
        {
            _context = context;
        }

        public async Task<MenuItem?> GetById(int id)
        {
            return await _context.MenuItems.FindAsync(id);
        }

        public async Task<IEnumerable<MenuItem>> GetAll()
        {
            return await _context.MenuItems
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<MenuItem>> GetByRestaurant(int restaurantId)
        {
            return await _context.MenuItems
                .Where(m => m.RestaurantId == restaurantId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<MenuItem>> GetAvailableByRestaurant(int restaurantId)
        {
            return await _context.MenuItems
                .Where(m => m.RestaurantId == restaurantId && m.IsAvailable)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task Add(MenuItem entity)
        {
            await _context.MenuItems.AddAsync(entity);
        }

        public void Update(MenuItem entity)
        {
            _context.MenuItems.Update(entity);
        }

        public void Delete(MenuItem entity)
        {
            _context.MenuItems.Remove(entity);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
