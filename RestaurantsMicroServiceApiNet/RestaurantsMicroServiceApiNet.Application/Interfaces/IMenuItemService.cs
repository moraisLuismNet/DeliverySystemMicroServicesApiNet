using RestaurantsMicroServiceApiNet.Application.DTOs;

namespace RestaurantsMicroServiceApiNet.Application.Interfaces
{
    public interface IMenuItemService
    {
        List<string> Errors { get; }
        Task<IEnumerable<MenuItemDTO>> GetByRestaurant(int restaurantId);
        Task<IEnumerable<MenuItemDTO>> GetAvailableByRestaurant(int restaurantId);
        Task<MenuItemDTO?> GetById(int id);
        Task<MenuItemDTO?> Add(CreateMenuItemDTO dto);
        Task<MenuItemDTO?> Update(int id, UpdateMenuItemDTO dto);
        Task<MenuItemDTO?> Delete(int id);
        Task<MenuItemDTO?> AdjustStock(int id, int delta);
    }
}
