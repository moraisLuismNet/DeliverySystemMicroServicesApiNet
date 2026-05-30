using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OrdersMicroServiceApiNet.Application.Interfaces;

namespace OrdersMicroServiceApiNet.Infrastructure.Services
{
    public class HttpWhatsAppService : IWhatsAppService
    {
        private readonly HttpClient _httpClient;
        private readonly string _notificationServiceUrl;
        private readonly ILogger<HttpWhatsAppService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpWhatsAppService(HttpClient httpClient, IConfiguration configuration, ILogger<HttpWhatsAppService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _notificationServiceUrl = configuration["Microservices:EmailSendingApi"] ?? "http://localhost:5006";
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

        public async Task SendOrderNotificationAsync(string phoneNumber, int orderId, string customerName, DateTime? scheduledAt = null)
        {
            try
            {
                AddAuthorizationHeader();
                var message = $"Hello {customerName}, your order #{orderId} has arrived. Enjoy your meal!";
                var request = new
                {
                    phoneNumber,
                    orderId,
                    customerName,
                    message,
                    scheduledAt = scheduledAt ?? DateTime.UtcNow.AddMinutes(10)
                };

                var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_notificationServiceUrl}/api/NotificationQueue", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to send WhatsApp for Order {OrderId}. Status: {Status}. Error: {Error}", orderId, response.StatusCode, error);
                }
                else
                {
                    _logger.LogInformation("Successfully queued WhatsApp notification for Order {OrderId}", orderId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending WhatsApp for Order {OrderId}", orderId);
            }
        }
    }
}
