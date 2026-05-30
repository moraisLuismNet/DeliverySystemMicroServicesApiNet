using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantsMicroServiceApiNet.Application.DTOs;
using RestaurantsMicroServiceApiNet.Application.Interfaces;
using RestaurantsMicroServiceApiNet.Helpers;

namespace RestaurantsMicroServiceApiNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemsController : BaseController
    {
        private readonly IMenuItemService _menuItemService;

        public MenuItemsController(IMenuItemService menuItemService, ResponseHelper responseHelper)
            : base(responseHelper)
        {
            _menuItemService = menuItemService;
        }

        [HttpGet("byRestaurant/{restaurantId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<MenuItemDTO>>>> GetByRestaurant(int restaurantId)
        {
            return await ExecuteAsync(async () => (IEnumerable<MenuItemDTO>?)await _menuItemService.GetByRestaurant(restaurantId), "Menu items retrieved successfully");
        }

        [HttpGet("available/{restaurantId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<MenuItemDTO>>>> GetAvailable(int restaurantId)
        {
            return await ExecuteAsync(async () => (IEnumerable<MenuItemDTO>?)await _menuItemService.GetAvailableByRestaurant(restaurantId), "Available menu items retrieved successfully");
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<MenuItemDTO>>> GetById(int id)
        {
            return await ExecuteAsync(async () => (MenuItemDTO?)await _menuItemService.GetById(id), "Menu item retrieved successfully");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<MenuItemDTO>>> Create([FromBody] CreateMenuItemDTO dto)
        {
            return await ExecuteAsync(async () => (MenuItemDTO?)await _menuItemService.Add(dto), "Menu item created successfully");
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<MenuItemDTO>>> Update(int id, [FromBody] UpdateMenuItemDTO dto)
        {
            return await ExecuteAsync(async () => (MenuItemDTO?)await _menuItemService.Update(id, dto), "Menu item updated successfully");
        }

        [HttpPatch("{id}/stock")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<MenuItemDTO>>> AdjustStock(int id, [FromBody] int delta)
        {
            return await ExecuteAsync(() => _menuItemService.AdjustStock(id, delta), "Stock adjusted successfully");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<MenuItemDTO>>> Delete(int id)
        {
            return await ExecuteAsync(async () => (MenuItemDTO?)await _menuItemService.Delete(id), "Menu item deleted successfully");
        }
    }
}
