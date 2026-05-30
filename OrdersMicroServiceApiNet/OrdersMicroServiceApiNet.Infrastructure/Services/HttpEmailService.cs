using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OrdersMicroServiceApiNet.Application.Interfaces;

namespace OrdersMicroServiceApiNet.Infrastructure.Services
{
    public class HttpEmailService : IEmailService
    {
        private readonly HttpClient _httpClient;
        private readonly string _emailServiceUrl;
        private readonly ILogger<HttpEmailService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpEmailService(HttpClient httpClient, IConfiguration configuration, ILogger<HttpEmailService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _emailServiceUrl = configuration["Microservices:EmailSendingApi"] ?? "http://localhost:5006";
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

        public async Task SendEmailAsync(string toEmail, string subject, string body, string emailType, int? orderId = null)
        {
            try
            {
                AddAuthorizationHeader();
                var emailRequest = new
                {
                    toEmail,
                    subject,
                    body,
                    scheduledSendTime = DateTime.UtcNow
                };

                var content = new StringContent(JsonSerializer.Serialize(emailRequest), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_emailServiceUrl}/api/EmailQueue", content);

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
