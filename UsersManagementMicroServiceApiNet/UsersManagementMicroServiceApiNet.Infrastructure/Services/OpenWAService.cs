using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using UsersManagementMicroServiceApiNet.Application.Interfaces;

namespace UsersManagementMicroServiceApiNet.Infrastructure.Services
{
    public class OpenWAService : IOpenWAService
    {
        private readonly HttpClient _httpClient;
        private readonly string _openwaUrl;
        private readonly ILogger<OpenWAService> _logger;

        public OpenWAService(HttpClient httpClient, IConfiguration configuration, ILogger<OpenWAService> logger)
        {
            _httpClient = httpClient;
            _openwaUrl = configuration["Microservices:OpenWA"] ?? "http://localhost:2785";
            var apiKey = configuration["Microservices:OpenWAApiKey"];
            if (!string.IsNullOrEmpty(apiKey))
                _httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);
            _logger = logger;
        }

        private static string SanitizeName(string email)
        {
            var sanitized = email.ToLowerInvariant()
                .Replace("@", "-at-")
                .Replace(".", "-dot-")
                .Replace("_", "-");
            var sb = new StringBuilder();
            foreach (var c in sanitized)
            {
                if (char.IsLetterOrDigit(c) || c == '-')
                    sb.Append(c);
            }
            return sb.ToString().Trim('-');
        }

        public async Task<string?> CreateSession(string name)
        {
            try
            {
                var sanitized = SanitizeName(name);
                var body = new { name = sanitized };
                var json = JsonSerializer.Serialize(body);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_openwaUrl}/api/sessions", content);
                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseBody);
                    return doc.RootElement.TryGetProperty("id", out var idProp) ? idProp.GetString() : null;
                }

                if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    _logger.LogInformation("Session {Name} already exists, looking it up", sanitized);
                    return await FindSessionIdByName(sanitized);
                }

                _logger.LogWarning("Failed to create session {Name}: {Status}", sanitized, response.StatusCode);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating session {Name}", name);
                return null;
            }
        }

        private async Task<string?> FindSessionIdByName(string name)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_openwaUrl}/api/sessions");
                if (!response.IsSuccessStatusCode) return null;

                var body = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(body);
                var sessions = doc.RootElement;

                if (sessions.ValueKind != JsonValueKind.Array) return null;

                foreach (var session in sessions.EnumerateArray())
                {
                    var sessionName = session.TryGetProperty("name", out var nameProp) ? nameProp.GetString() : null;
                    if (sessionName == name)
                    {
                        return session.TryGetProperty("id", out var idProp) ? idProp.GetString() : null;
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error finding session by name {Name}", name);
                return null;
            }
        }

        public async Task<bool> StartSession(string sessionId)
        {
            try
            {
                var response = await _httpClient.PostAsync($"{_openwaUrl}/api/sessions/{sessionId}/start", null);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting session {Session}", sessionId);
                return false;
            }
        }

        public async Task<string?> GetQrCode(string sessionId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_openwaUrl}/api/sessions/{sessionId}/qr");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(content);
                    if (doc.RootElement.TryGetProperty("qrCode", out var qrProp))
                        return qrProp.GetString();
                    return content;
                }
                _logger.LogWarning("Failed to get QR for session {Session}: {Status}", sessionId, response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting QR for session {Session}", sessionId);
            }
            return null;
        }

        public async Task<bool> ResetSession(string sessionId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_openwaUrl}/api/sessions/{sessionId}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting session {Session}", sessionId);
                return false;
            }
        }

        public async Task<(string Status, string? Phone)> GetSessionStatus(string sessionId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_openwaUrl}/api/sessions/{sessionId}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    if (!string.IsNullOrEmpty(content))
                    {
                        using var doc = JsonDocument.Parse(content);
                        var root = doc.RootElement;

                        var status = root.TryGetProperty("status", out var statusProp)
                            ? statusProp.GetString()
                            : "unknown";

                        var phone = root.TryGetProperty("phone", out var phoneProp)
                            ? phoneProp.GetString()
                            : null;

                        return (status ?? "unknown", phone);
                    }
                    return ("ready", null);
                }
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return ("unknown", null);
                }
                _logger.LogWarning("Failed to get session status for {Session}: {Status}", sessionId, response.StatusCode);
                return ("unknown", null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting session status for {Session}", sessionId);
                return ("unknown", null);
            }
        }
    }
}
