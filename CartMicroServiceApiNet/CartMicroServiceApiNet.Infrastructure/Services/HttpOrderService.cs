using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CartMicroServiceApiNet.Application.DTOs;
using CartMicroServiceApiNet.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CartMicroServiceApiNet.Infrastructure.Services
{
    public class HttpOrderService : IHttpOrderService
    {
        private readonly HttpClient _httpClient;
        private readonly string _ordersServiceUrl;
        private readonly ILogger<HttpOrderService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpOrderService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<HttpOrderService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _ordersServiceUrl = configuration["Microservices:OrdersApi"] ?? "http://localhost:5000";
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<int?> CreateOrder(string userEmail, CheckoutRequestDTO checkoutInfo, List<CartItemDTO> items)
        {
            try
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

                var orderItems = items.Select(i => new
                {
                    menuItemId = i.MenuItemId,
                    menuItemName = i.MenuItemName,
                    quantity = i.Quantity,
                    unitPrice = i.UnitPrice
                }).ToList();

                var restaurantName = items.FirstOrDefault()?.RestaurantName ?? "";
                var payload = new
                {
                    userEmail = userEmail,
                    restaurantId = checkoutInfo.RestaurantId,
                    restaurantName = restaurantName,
                    deliveryAddress = checkoutInfo.DeliveryAddress,
                    reference = checkoutInfo.Reference,
                    origin = checkoutInfo.Origin,
                    items = orderItems
                };

                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_ordersServiceUrl}/api/Orders", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseBody);
                    if (doc.RootElement.TryGetProperty("data", out var dataElement) &&
                        dataElement.TryGetProperty("id", out var idElement))
                    {
                        return idElement.GetInt32();
                    }
                }

                _logger.LogWarning("Failed to create order. Status: {Status}, Body: {Body}", response.StatusCode, await response.Content.ReadAsStringAsync());
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order for user {User}", userEmail);
                return null;
            }
        }
    }
}
