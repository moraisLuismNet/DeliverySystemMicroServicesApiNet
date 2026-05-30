using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationMicroServiceApiNet.Domain.Interfaces;
using NotificationMicroServiceApiNet.Infrastructure.Configuration;

namespace NotificationMicroServiceApiNet.Infrastructure.Providers
{
    public class BrevoEmailProvider : IEmailProvider
    {
        private readonly HttpClient _httpClient;
        private readonly EmailConfiguration _config;
        private readonly ILogger<BrevoEmailProvider> _logger;

        public BrevoEmailProvider(
            HttpClient httpClient,
            IOptions<EmailConfiguration> config,
            ILogger<BrevoEmailProvider> logger)
        {
            _httpClient = httpClient;
            _config = config.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var request = new
            {
                sender = new { email = _config.FromEmail, name = _config.FromName },
                to = new[] { new { email = to } },
                subject = subject,
                htmlContent = body
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("api-key", _config.BrevoApiKey);
            _httpClient.DefaultRequestHeaders.Add("accept", "application/json");

            var response = await _httpClient.PostAsync("https://api.brevo.com/v3/smtp/email", content);

            if (!response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to send email: {response.StatusCode} - {responseContent}");
            }
        }
    }
}
