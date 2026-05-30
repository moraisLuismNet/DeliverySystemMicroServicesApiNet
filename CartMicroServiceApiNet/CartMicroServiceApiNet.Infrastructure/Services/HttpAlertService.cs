using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CartMicroServiceApiNet.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CartMicroServiceApiNet.Infrastructure.Services
{
    public class HttpAlertService : IAlertService
    {
        private readonly HttpClient _httpClient;
        private readonly string _notificationServiceUrl;
        private readonly string _adminEmail;
        private readonly ILogger<HttpAlertService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpAlertService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<HttpAlertService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _notificationServiceUrl = configuration["Microservices:NotificationApi"] ?? "http://localhost:5006";
            _adminEmail = configuration["AlertSettings:AdminEmail"] ?? "luism.desarrollo@gmail.com";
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

        public async Task SendLowStockAlertAsync(int menuItemId, string menuItemName, int currentStock)
        {
            try
            {
                AddAuthorizationHeader();
                var subject = $"Low Stock Alert: {menuItemName}";
                var body = $@"
                    <div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #ccc; border-radius: 5px;'>
                        <h2 style='color: #d9534f;'>Low Stock Warning</h2>
                        <p>The stock for the following menu item has dropped below 5 units:</p>
                        <ul>
                            <li><strong>ID:</strong> {menuItemId}</li>
                            <li><strong>Name:</strong> {menuItemName}</li>
                            <li><strong>Remaining Stock:</strong> {currentStock}</li>
                        </ul>
                        <p>Please restock soon.</p>
                    </div>";

                var request = new
                {
                    toEmail = _adminEmail,
                    subject,
                    body,
                    scheduledSendTime = (DateTime?)DateTime.UtcNow
                };

                var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_notificationServiceUrl}/api/EmailQueue", content);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Low stock alert sent for MenuItem {Id}: {Name} (stock: {Stock})", menuItemId, menuItemName, currentStock);
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to send low stock alert. Status: {Status}. Error: {Error}", response.StatusCode, error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending low stock alert for MenuItem {Id}: {Name}", menuItemId, menuItemName);
            }
        }
    }
}
