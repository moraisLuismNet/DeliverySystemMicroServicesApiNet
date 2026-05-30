using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PaymentMicroServiceApiNet.Application.DTOs;
using PaymentMicroServiceApiNet.Application.Interfaces;

namespace PaymentMicroServiceApiNet.Infrastructure.Services
{
    public class HttpOrderService : IOrderService
    {
        private readonly HttpClient _httpClient;
        private readonly string _ordersServiceUrl;
        private readonly ILogger<HttpOrderService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpOrderService(HttpClient httpClient, IConfiguration configuration, ILogger<HttpOrderService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _ordersServiceUrl = configuration["Microservices:OrdersApi"] ?? "http://localhost:5000";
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

        public async Task<OrderDTO?> GetOrderById(int orderId)
        {
            try
            {
                AddAuthorizationHeader();
                var response = await _httpClient.GetAsync($"{_ordersServiceUrl}/api/Orders/{orderId}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(content);
                    if (doc.RootElement.TryGetProperty("data", out var dataElement))
                    {
                        return JsonSerializer.Deserialize<OrderDTO>(dataElement.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                    return await response.Content.ReadFromJsonAsync<OrderDTO>();
                }
                _logger.LogWarning("Failed to fetch order {OrderId}. Status: {Status}", orderId, response.StatusCode);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching order {OrderId}", orderId);
                return null;
            }
        }

        public async Task<bool> UpdateOrderStatus(int orderId, string status)
        {
            try
            {
                AddAuthorizationHeader();
                var content = new StringContent($"\"{status}\"", Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{_ordersServiceUrl}/api/Orders/{orderId}/status", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order {OrderId} status to {Status}", orderId, status);
                return false;
            }
        }
    }
}
