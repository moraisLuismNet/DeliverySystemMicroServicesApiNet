using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationMicroServiceApiNet.Application.Interfaces;
using NotificationMicroServiceApiNet.Infrastructure.Configuration;

namespace NotificationMicroServiceApiNet.Infrastructure.Providers
{
    public class OpenWASessionService : IOpenWASessionService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly WhatsAppConfiguration _config;
        private readonly ILogger<OpenWASessionService> _logger;

        public OpenWASessionService(IHttpClientFactory httpClientFactory, IOptions<WhatsAppConfiguration> config, ILogger<OpenWASessionService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _config = config.Value;
            _logger = logger;
        }

        public async Task<OpenWASessionResult> CreateSessionAsync(string name)
        {
            using var httpClient = _httpClientFactory.CreateClient();
            try
            {
                var baseUrl = _config.BaseUrl.TrimEnd('/');
                var apiKey = _config.ApiKey;

                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("X-API-Key", apiKey);

                var safeName = SanitizeSessionName(name);
                _logger.LogInformation("Creating OpenWA session: original={Name}, safe={SafeName}", name, safeName);

                var bodyJson = JsonSerializer.Serialize(new { name = safeName });
                var createResponse = await httpClient.PostAsync($"{baseUrl}/sessions",
                    new StringContent(bodyJson, System.Text.Encoding.UTF8, "application/json"));

                if (!createResponse.IsSuccessStatusCode)
                {
                    var errorBody = await createResponse.Content.ReadAsStringAsync();
                    _logger.LogError("OpenWA create session failed: {Error}", errorBody);
                    return new OpenWASessionResult
                    {
                        Success = false,
                        ErrorMessage = $"OpenWA create session error ({createResponse.StatusCode}): {errorBody}"
                    };
                }

                var session = await createResponse.Content.ReadFromJsonAsync<SessionDto>();
                if (session == null)
                {
                    return new OpenWASessionResult
                    {
                        Success = false,
                        ErrorMessage = "OpenWA returned null session after creation"
                    };
                }

                _logger.LogInformation("Session created: Id={Id}, Status={Status}", session.Id, session.Status);

                var startResponse = await httpClient.PostAsync($"{baseUrl}/sessions/{session.Id}/start", null);
                if (!startResponse.IsSuccessStatusCode)
                {
                    _logger.LogError("Start session returned {Status} after creation, aborting", startResponse.StatusCode);
                    return new OpenWASessionResult
                    {
                        Success = false,
                        ErrorMessage = $"Start session returned {startResponse.StatusCode} after creation"
                    };
                }

                for (var attempt = 0; attempt < 30; attempt++)
                {
                    await Task.Delay(1000);

                    var qrResponse = await httpClient.GetAsync($"{baseUrl}/sessions/{session.Id}/qr");
                    if (!qrResponse.IsSuccessStatusCode) continue;

                    var qrBody = await qrResponse.Content.ReadAsStringAsync();
                    var qrResult = JsonSerializer.Deserialize<QrResponse>(qrBody);
                    if (qrResult == null || string.IsNullOrWhiteSpace(qrResult.QrCode)) continue;

                    _logger.LogInformation("QR obtained for session {SessionId}", session.Id);
                    return new OpenWASessionResult
                    {
                        Success = true,
                        SessionId = session.Id,
                        QrCode = qrResult.QrCode,
                        QrImage = qrResult.QrCode
                    };
                }

                _logger.LogWarning("Session {SessionId} created but QR not available after polling", session.Id);
                return new OpenWASessionResult
                {
                    Success = true,
                    SessionId = session.Id,
                    QrCode = null,
                    QrImage = null
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating OpenWA session");
                return new OpenWASessionResult
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        public async Task<string?> EnsureSessionActiveAsync(string sessionName)
        {
            using var httpClient = _httpClientFactory.CreateClient();
            try
            {
                var baseUrl = _config.BaseUrl.TrimEnd('/');
                var apiKey = _config.ApiKey;

                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("X-API-Key", apiKey);

                var listResponse = await httpClient.GetAsync($"{baseUrl}/sessions");
                if (!listResponse.IsSuccessStatusCode) return null;

                var sessionsJson = await listResponse.Content.ReadAsStringAsync();
                var sessions = JsonSerializer.Deserialize<List<SessionDto>>(sessionsJson);
                var existingSession = sessions?.FirstOrDefault(s => s.Name == sessionName);

                if (existingSession != null)
                {
                    if (existingSession.Status == "ready")
                        return existingSession.Id;

                    _logger.LogInformation("Session '{Name}' found with status '{Status}', UUID={Id}",
                        sessionName, existingSession.Status, existingSession.Id);

                    var startResponse = await httpClient.PostAsync($"{baseUrl}/sessions/{existingSession.Id}/start", null);
                    if (startResponse.IsSuccessStatusCode)
                        return existingSession.Id;

                    _logger.LogWarning("Start session returned {Status}, deleting stuck session '{Name}' and recreating...",
                        startResponse.StatusCode, sessionName);

                    await httpClient.DeleteAsync($"{baseUrl}/sessions/{existingSession.Id}");
                }

                _logger.LogInformation("Session '{Name}' not found, creating...", sessionName);

                var safeName = SanitizeSessionName(sessionName);
                var bodyJson = JsonSerializer.Serialize(new { name = safeName });
                var createResponse = await httpClient.PostAsync($"{baseUrl}/sessions",
                    new StringContent(bodyJson, System.Text.Encoding.UTF8, "application/json"));

                if (!createResponse.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to create session '{Name}': {Status}", sessionName, createResponse.StatusCode);
                    return null;
                }

                var session = await createResponse.Content.ReadFromJsonAsync<SessionDto>();
                if (session == null) return null;

                _logger.LogInformation("Session '{Name}' created: UUID={Id}", sessionName, session.Id);

                var createStartResponse = await httpClient.PostAsync($"{baseUrl}/sessions/{session.Id}/start", null);
                if (!createStartResponse.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to start session '{Name}': {Status}", sessionName, createStartResponse.StatusCode);
                    return null;
                }

                return session.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ensuring session '{SessionName}' is active", sessionName);
                return null;
            }
        }

        public async Task<SessionStatus?> GetSessionStatusAsync(string sessionName)
        {
            using var httpClient = _httpClientFactory.CreateClient();
            try
            {
                var baseUrl = _config.BaseUrl.TrimEnd('/');
                var apiKey = _config.ApiKey;

                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("X-API-Key", apiKey);

                var listResponse = await httpClient.GetAsync($"{baseUrl}/sessions");
                if (!listResponse.IsSuccessStatusCode) return null;

                var sessionsJson = await listResponse.Content.ReadAsStringAsync();
                var sessions = JsonSerializer.Deserialize<List<SessionDto>>(sessionsJson);
                var match = sessions?.FirstOrDefault(s => s.Name == sessionName);
                if (match == null) return null;

                return new SessionStatus
                {
                    Id = match.Id,
                    Name = match.Name,
                    Status = match.Status,
                    Phone = match.Phone
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting session status for {SessionName}", sessionName);
                return null;
            }
        }

        public async Task<byte[]?> GetQrImageAsync(string sessionId)
        {
            using var httpClient = _httpClientFactory.CreateClient();
            try
            {
                var baseUrl = _config.BaseUrl.TrimEnd('/');
                var apiKey = _config.ApiKey;

                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("X-API-Key", apiKey);

                var resolvedId = await ResolveSessionIdAsync(httpClient, baseUrl, sessionId) ?? sessionId;

                var qrResponse = await httpClient.GetAsync($"{baseUrl}/sessions/{resolvedId}/qr");
                if (!qrResponse.IsSuccessStatusCode) return null;

                var qrBody = await qrResponse.Content.ReadAsStringAsync();
                var qrResult = JsonSerializer.Deserialize<QrResponse>(qrBody);
                if (qrResult?.QrCode == null) return null;

                const string prefix = "data:image/png;base64,";
                if (!qrResult.QrCode.StartsWith(prefix)) return null;

                var base64Data = qrResult.QrCode[prefix.Length..];
                return Convert.FromBase64String(base64Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching QR image for session {SessionId}", sessionId);
                return null;
            }
        }

        private static async Task<string?> ResolveSessionIdAsync(HttpClient httpClient, string apiBase, string sessionId)
        {
            var sessionsJson = await httpClient.GetStringAsync($"{apiBase}/sessions");
            var sessions = JsonSerializer.Deserialize<List<SessionDto>>(sessionsJson);
            var match = sessions?.FirstOrDefault(s =>
                s.Id == sessionId || s.Name == sessionId);
            return match?.Id;
        }

        private static string SanitizeSessionName(string name)
        {
            return name.Replace("_", "-");
        }
    }

    public class SessionDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("phone")]
        public string? Phone { get; set; }
    }

    public class QrResponse
    {
        [JsonPropertyName("qrCode")]
        public string? QrCode { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;
    }
}
