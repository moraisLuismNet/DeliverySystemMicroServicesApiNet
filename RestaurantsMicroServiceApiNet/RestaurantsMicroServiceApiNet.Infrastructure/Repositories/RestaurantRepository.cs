using Microsoft.EntityFrameworkCore;
using RestaurantsMicroServiceApiNet.Domain.Entities;
using RestaurantsMicroServiceApiNet.Domain.Interfaces;
using RestaurantsMicroServiceApiNet.Infrastructure.Data;

namespace RestaurantsMicroServiceApiNet.Infrastructure.Repositories
{
    public class RestaurantRepository : IRestaurantRepository
    {
        private readonly RestaurantsContext _context;

        public RestaurantRepository(RestaurantsContext context)
        {
            _context = context;
        }

        public async Task<Restaurant?> GetById(int id)
        {
            return await _context.Restaurants.FindAsync(id);
        }

        public async Task<IEnumerable<Restaurant>> GetAll()
        {
            return await _context.Restaurants
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<Restaurant>> GetActive()
        {
            return await _context.Restaurants
                .Where(r => r.IsActive)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<Restaurant>> SearchByName(string text)
        {
            return await _context.Restaurants
                .Where(r => r.Name.Contains(text))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task Add(Restaurant entity)
        {
            await _context.Restaurants.AddAsync(entity);
        }

        public void Update(Restaurant entity)
        {
            _context.Restaurants.Update(entity);
        }

        public void Delete(Restaurant entity)
        {
            _context.Restaurants.Remove(entity);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
