using RestaurantsMicroServiceApiNet.Domain.Entities;

namespace RestaurantsMicroServiceApiNet.Domain.Interfaces
{
    public interface IRestaurantRepository : IRepository<Restaurant>
    {
        Task<IEnumerable<Restaurant>> GetActive();
        Task<IEnumerable<Restaurant>> SearchByName(string text);
    }
}
