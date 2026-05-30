using RestaurantsMicroServiceApiNet.Domain.Entities;

namespace RestaurantsMicroServiceApiNet.Domain.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<IEnumerable<Category>> GetActive();
    }
}
