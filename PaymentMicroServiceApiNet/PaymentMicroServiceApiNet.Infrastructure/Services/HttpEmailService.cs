using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PaymentMicroServiceApiNet.Application.Interfaces;

namespace PaymentMicroServiceApiNet.Infrastructure.Services
{
    public class HttpEmailService : IEmailService
    {
        private readonly HttpClient _httpClient;
        private readonly string _notificationServiceUrl;
        private readonly ILogger<HttpEmailService> _logger;

        public HttpEmailService(HttpClient httpClient, IConfiguration configuration, ILogger<HttpEmailService> logger)
        {
            _httpClient = httpClient;
            _notificationServiceUrl = configuration["Microservices:NotificationApi"] ?? "http://localhost:5013";
            _logger = logger;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body, string emailType, int? orderId = null)
        {
            try
            {
                var emailRequest = new
                {
                    toEmail,
                    subject,
                    body,
                    emailType,
                    scheduledSendTime = DateTime.UtcNow,
                    orderId
                };

                var content = new StringContent(JsonSerializer.Serialize(emailRequest), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_notificationServiceUrl}/api/EmailQueue", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to send email to {ToEmail}. Status: {Status}. Error: {Error}", toEmail, response.StatusCode, error);
                }
                else
                {
                    _logger.LogInformation("Successfully queued email to {ToEmail}", toEmail);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email to {ToEmail}", toEmail);
            }
        }
    }
}
