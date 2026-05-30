using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CartMicroServiceApiNet.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CartMicroServiceApiNet.Infrastructure.Services
{
    public class HttpPaymentService : IHttpPaymentService
    {
        private readonly HttpClient _httpClient;
        private readonly string _paymentServiceUrl;
        private readonly ILogger<HttpPaymentService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpPaymentService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<HttpPaymentService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _paymentServiceUrl = configuration["Microservices:PaymentApi"] ?? "http://localhost:5003";
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string?> CreateCheckoutSession(int orderId)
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

                var payload = new { orderId = orderId, currency = "eur" };
                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_paymentServiceUrl}/api/Payment/create-checkout-session", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseBody);
                    if (doc.RootElement.TryGetProperty("data", out var dataElement) &&
                        dataElement.TryGetProperty("sessionUrl", out var urlElement))
                    {
                        return urlElement.GetString();
                    }
                }

                _logger.LogWarning("Failed to create checkout session for order {OrderId}. Status: {Status}", orderId, response.StatusCode);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating checkout session for order {OrderId}", orderId);
                return null;
            }
        }
    }
}
