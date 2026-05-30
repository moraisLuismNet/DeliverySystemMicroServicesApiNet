using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationMicroServiceApiNet.Application.Interfaces;
using NotificationMicroServiceApiNet.Domain.Interfaces;
using NotificationMicroServiceApiNet.Infrastructure.Configuration;

namespace NotificationMicroServiceApiNet.Infrastructure.Providers
{
    public class OpenWAWhatsAppProvider : IWhatsAppProvider
    {
        private readonly HttpClient _httpClient;
        private readonly WhatsAppConfiguration _config;
        private readonly ILogger<OpenWAWhatsAppProvider> _logger;
        private readonly IOpenWASessionService _sessionService;

        public OpenWAWhatsAppProvider(
            HttpClient httpClient,
            IOptions<WhatsAppConfiguration> config,
            ILogger<OpenWAWhatsAppProvider> logger,
            IOpenWASessionService sessionService)
        {
            _httpClient = httpClient;
            _config = config.Value;
            _logger = logger;
            _sessionService = sessionService;
        }

        public async Task SendTextAsync(string phoneNumber, string message)
        {
            var baseUrl = _config.BaseUrl.TrimEnd('/');
            var apiKey = _config.ApiKey;
            var sessionName = string.IsNullOrEmpty(_config.SessionId) ? "delivery-session" : _config.SessionId;

            var activeSessionId = await _sessionService.EnsureSessionActiveAsync(sessionName);
            if (string.IsNullOrEmpty(activeSessionId))
            {
                _logger.LogError("Failed to ensure OpenWA session '{SessionName}' is active", sessionName);
                throw new InvalidOperationException($"Session '{sessionName}' is not active.");
            }

            var chatId = FormatChatId(phoneNumber);
            var payload = new { chatId, text = message };
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Remove("X-API-Key");
            if (!string.IsNullOrEmpty(apiKey))
                _httpClient.DefaultRequestHeaders.Add("X-API-Key", apiKey);

            var response = await _httpClient.PostAsync($"{baseUrl}/sessions/{activeSessionId}/messages/send-text", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("OpenWA send failed: {Error}", error);
                throw new InvalidOperationException($"WhatsApp send failed: {error}");
            }

            _logger.LogInformation("WhatsApp message sent to {To}", phoneNumber);
        }

        private static string FormatChatId(string phoneNumber)
        {
            var clean = phoneNumber.Replace("+", "").Replace("-", "").Replace(" ", "");
            return $"{clean}@c.us";
        }
    }
}
