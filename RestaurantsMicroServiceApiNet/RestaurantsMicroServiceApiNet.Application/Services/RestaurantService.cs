using Microsoft.Extensions.Logging;
using RestaurantsMicroServiceApiNet.Application.DTOs;
using RestaurantsMicroServiceApiNet.Application.Interfaces;
using RestaurantsMicroServiceApiNet.Application.Mappings;
using RestaurantsMicroServiceApiNet.Domain.Entities;
using RestaurantsMicroServiceApiNet.Domain.Interfaces;

namespace RestaurantsMicroServiceApiNet.Application.Services
{
    public class RestaurantService : IRestaurantService
    {
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly ILogger<RestaurantService> _logger;

        public List<string> Errors { get; private set; } = new List<string>();

        public RestaurantService(IRestaurantRepository restaurantRepository, ILogger<RestaurantService> logger)
        {
            _restaurantRepository = restaurantRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<RestaurantDTO>> GetAll()
        {
            _logger.LogInformation("Getting all restaurants");
            var restaurants = await _restaurantRepository.GetAll();
            return restaurants.Select(r => r.ToDTO()).Where(dto => dto != null)!;
        }

        public async Task<IEnumerable<RestaurantDTO>> GetActive()
        {
            _logger.LogInformation("Getting active restaurants");
            var restaurants = await _restaurantRepository.GetActive();
            return restaurants.Select(r => r.ToDTO()).Where(dto => dto != null)!;
        }

        public async Task<RestaurantDTO?> GetById(int id)
        {
            _logger.LogInformation("Getting restaurant by ID: {Id}", id);
            var restaurant = await _restaurantRepository.GetById(id);
            return restaurant.ToDTO();
        }

        public async Task<RestaurantDTO?> Add(CreateRestaurantDTO dto)
        {
            Errors.Clear();
            _logger.LogInformation("Creating new restaurant: {Name}", dto.Name);
            var restaurant = dto.ToEntity();
            await _restaurantRepository.Add(restaurant);
            await _restaurantRepository.Save();
            return restaurant.ToDTO();
        }

        public async Task<RestaurantDTO?> Update(int id, UpdateRestaurantDTO dto)
        {
            Errors.Clear();
            _logger.LogInformation("Updating restaurant ID: {Id}", id);
            var existingRestaurant = await _restaurantRepository.GetById(id);
            if (existingRestaurant == null)
            {
                Errors.Add("Restaurant not found");
                return null;
            }
            dto.UpdateEntity(existingRestaurant);
            _restaurantRepository.Update(existingRestaurant);
            await _restaurantRepository.Save();
            return existingRestaurant.ToDTO();
        }

        public async Task<RestaurantDTO?> Delete(int id)
        {
            _logger.LogInformation("Deactivating restaurant ID: {Id}", id);
            var restaurant = await _restaurantRepository.GetById(id);
            if (restaurant == null)
                return null;

            restaurant.IsActive = false;
            restaurant.UpdatedAt = DateTime.UtcNow;
            _restaurantRepository.Update(restaurant);
            await _restaurantRepository.Save();

            return restaurant.ToDTO();
        }
    }
}
