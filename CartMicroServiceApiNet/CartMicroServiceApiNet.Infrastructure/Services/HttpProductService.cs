using System.Net.Http.Headers;
using System.Text.Json;
using CartMicroServiceApiNet.Application.DTOs;
using CartMicroServiceApiNet.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CartMicroServiceApiNet.Infrastructure.Services
{
    public class HttpProductService : IProductService
    {
        private readonly HttpClient _httpClient;
        private readonly string _restaurantsServiceUrl;
        private readonly ILogger<HttpProductService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpProductService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<HttpProductService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _restaurantsServiceUrl = configuration["Microservices:RestaurantsApi"] ?? "http://localhost:5275";
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        private void AddAuthorizationHeader()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context != null)
            {
                var token = context.Request.Headers["Authorization"].FirstOrDefault();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(token);
                }
            }
        }

        public async Task<MenuItemDTO?> GetProductById(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_restaurantsServiceUrl}/api/menuitems/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(content);

                    if (doc.RootElement.TryGetProperty("data", out var dataElement))
                    {
                        return JsonSerializer.Deserialize<MenuItemDTO>(dataElement.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }

                    return JsonSerializer.Deserialize<MenuItemDTO>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting menu item {Id}", id);
            }
            return null;
        }

        public async Task<bool> AdjustStock(int menuItemId, int delta)
        {
            try
            {
                AddAuthorizationHeader();
                var json = System.Text.Json.JsonSerializer.Serialize(delta);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                var response = await _httpClient.PatchAsync($"{_restaurantsServiceUrl}/api/menuitems/{menuItemId}/stock", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adjusting stock for menu item {MenuItemId} by {Delta}", menuItemId, delta);
                return false;
            }
        }

        public async Task EnrichCartDTO(CartDTO cartDTO)
        {
            if (cartDTO == null) return;
            foreach (var item in cartDTO.Items)
            {
                await EnrichCartItemDTO(item);
            }
        }

        public async Task EnrichCartItemDTO(CartItemDTO itemDto)
        {
            if (itemDto == null) return;
            var product = await GetProductById(itemDto.MenuItemId);
            if (product != null)
            {
                itemDto.MenuItemName = product.Name;
                itemDto.ImageUrl = product.ImageUrl;
                itemDto.Stock = product.Stock;
                itemDto.RestaurantId = product.RestaurantId;
                itemDto.RestaurantName = product.RestaurantName;
            }
        }
    }
}
