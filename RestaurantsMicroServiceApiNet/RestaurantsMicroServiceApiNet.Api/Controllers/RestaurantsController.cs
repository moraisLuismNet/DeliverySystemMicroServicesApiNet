using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantsMicroServiceApiNet.Application.DTOs;
using RestaurantsMicroServiceApiNet.Application.Interfaces;
using RestaurantsMicroServiceApiNet.Helpers;

namespace RestaurantsMicroServiceApiNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantsController : BaseController
    {
        private readonly IRestaurantService _restaurantService;

        public RestaurantsController(IRestaurantService restaurantService, ResponseHelper responseHelper)
            : base(responseHelper)
        {
            _restaurantService = restaurantService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<RestaurantDTO>>>> GetAll()
        {
            return await ExecuteAsync(async () => (IEnumerable<RestaurantDTO>?)await _restaurantService.GetAll(), "Restaurants retrieved successfully");
        }

        [HttpGet("active")]
        public async Task<ActionResult<ApiResponse<IEnumerable<RestaurantDTO>>>> GetActive()
        {
            return await ExecuteAsync(async () => (IEnumerable<RestaurantDTO>?)await _restaurantService.GetActive(), "Active restaurants retrieved successfully");
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<RestaurantDTO>>> GetById(int id)
        {
            return await ExecuteAsync(async () => (RestaurantDTO?)await _restaurantService.GetById(id), "Restaurant retrieved successfully");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<RestaurantDTO>>> Create([FromBody] CreateRestaurantDTO dto)
        {
            return await ExecuteAsync(async () => (RestaurantDTO?)await _restaurantService.Add(dto), "Restaurant created successfully");
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<RestaurantDTO>>> Update(int id, [FromBody] UpdateRestaurantDTO dto)
        {
            return await ExecuteAsync(async () => (RestaurantDTO?)await _restaurantService.Update(id, dto), "Restaurant updated successfully");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<RestaurantDTO>>> Delete(int id)
        {
            return await ExecuteAsync(async () => (RestaurantDTO?)await _restaurantService.Delete(id), "Restaurant deactivated successfully");
        }
    }
}
