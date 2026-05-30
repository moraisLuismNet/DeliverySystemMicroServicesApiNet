using RestaurantsMicroServiceApiNet.Application.DTOs;

namespace RestaurantsMicroServiceApiNet.Application.Interfaces
{
    public interface IRestaurantService
    {
        List<string> Errors { get; }
        Task<IEnumerable<RestaurantDTO>> GetAll();
        Task<IEnumerable<RestaurantDTO>> GetActive();
        Task<RestaurantDTO?> GetById(int id);
        Task<RestaurantDTO?> Add(CreateRestaurantDTO dto);
        Task<RestaurantDTO?> Update(int id, UpdateRestaurantDTO dto);
        Task<RestaurantDTO?> Delete(int id);
    }
}
