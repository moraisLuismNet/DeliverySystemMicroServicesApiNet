using RestaurantsMicroServiceApiNet.Domain.Entities;

namespace RestaurantsMicroServiceApiNet.Domain.Interfaces
{
    public interface IMenuItemRepository : IRepository<MenuItem>
    {
        Task<IEnumerable<MenuItem>> GetByRestaurant(int restaurantId);
        Task<IEnumerable<MenuItem>> GetAvailableByRestaurant(int restaurantId);
    }
}
