using Microsoft.Extensions.Logging;
using RestaurantsMicroServiceApiNet.Application.DTOs;
using RestaurantsMicroServiceApiNet.Application.Interfaces;
using RestaurantsMicroServiceApiNet.Application.Mappings;
using RestaurantsMicroServiceApiNet.Domain.Entities;
using RestaurantsMicroServiceApiNet.Domain.Interfaces;

namespace RestaurantsMicroServiceApiNet.Application.Services
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IMenuItemRepository _menuItemRepository;
        private readonly ILogger<MenuItemService> _logger;

        public List<string> Errors { get; private set; } = new List<string>();

        public MenuItemService(IMenuItemRepository menuItemRepository, ILogger<MenuItemService> logger)
        {
            _menuItemRepository = menuItemRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<MenuItemDTO>> GetByRestaurant(int restaurantId)
        {
            _logger.LogInformation("Getting menu items for restaurant ID: {RestaurantId}", restaurantId);
            var menuItems = await _menuItemRepository.GetByRestaurant(restaurantId);
            return menuItems.Select(m => m.ToDTO()).Where(dto => dto != null)!;
        }

        public async Task<IEnumerable<MenuItemDTO>> GetAvailableByRestaurant(int restaurantId)
        {
            _logger.LogInformation("Getting available menu items for restaurant ID: {RestaurantId}", restaurantId);
            var menuItems = await _menuItemRepository.GetAvailableByRestaurant(restaurantId);
            return menuItems.Select(m => m.ToDTO()).Where(dto => dto != null)!;
        }

        public async Task<MenuItemDTO?> GetById(int id)
        {
            _logger.LogInformation("Getting menu item by ID: {Id}", id);
            var menuItem = await _menuItemRepository.GetById(id);
            return menuItem.ToDTO();
        }

        public async Task<MenuItemDTO?> Add(CreateMenuItemDTO dto)
        {
            Errors.Clear();
            _logger.LogInformation("Creating new menu item: {Name}", dto.Name);
            var menuItem = dto.ToEntity();
            await _menuItemRepository.Add(menuItem);
            await _menuItemRepository.Save();
            return menuItem.ToDTO();
        }

        public async Task<MenuItemDTO?> Update(int id, UpdateMenuItemDTO dto)
        {
            Errors.Clear();
            _logger.LogInformation("Updating menu item ID: {Id}", id);
            var existingMenuItem = await _menuItemRepository.GetById(id);
            if (existingMenuItem == null)
            {
                Errors.Add("Menu item not found");
                return null;
            }
            dto.UpdateEntity(existingMenuItem);
            _menuItemRepository.Update(existingMenuItem);
            await _menuItemRepository.Save();
            return existingMenuItem.ToDTO();
        }

        public async Task<MenuItemDTO?> Delete(int id)
        {
            _logger.LogInformation("Deleting menu item ID: {Id}", id);
            var menuItem = await _menuItemRepository.GetById(id);
            if (menuItem == null)
                return null;

            _menuItemRepository.Delete(menuItem);
            await _menuItemRepository.Save();

            return menuItem.ToDTO();
        }

        public async Task<MenuItemDTO?> AdjustStock(int id, int delta)
        {
            Errors.Clear();
            _logger.LogInformation("Adjusting stock for menu item ID: {Id} by {Delta}", id, delta);
            var menuItem = await _menuItemRepository.GetById(id);
            if (menuItem == null)
            {
                Errors.Add("Menu item not found");
                return null;
            }

            int newStock = menuItem.Stock + delta;
            if (newStock < 0)
            {
                Errors.Add("Insufficient stock");
                return null;
            }

            menuItem.Stock = newStock;
            _menuItemRepository.Update(menuItem);
            await _menuItemRepository.Save();

            return menuItem.ToDTO();
        }
    }
}
