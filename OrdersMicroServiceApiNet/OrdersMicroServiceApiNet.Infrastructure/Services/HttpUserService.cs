using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OrdersMicroServiceApiNet.Application.DTOs;
using OrdersMicroServiceApiNet.Application.Interfaces;

namespace OrdersMicroServiceApiNet.Infrastructure.Services
{
    public class HttpUserService : IUserService
    {
        private readonly HttpClient _httpClient;
        private readonly string _usersServiceUrl;
        private readonly ILogger<HttpUserService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpUserService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<HttpUserService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _usersServiceUrl = configuration["Microservices:UsersApi"] ?? "http://localhost:5000";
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

        public async Task<UserDTO?> GetUserByEmail(string email)
        {
            try
            {
                AddAuthorizationHeader();
                var response = await _httpClient.GetAsync($"{_usersServiceUrl}/api/users/{email}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(content);
                    if (doc.RootElement.TryGetProperty("data", out var dataElement))
                    {
                        return JsonSerializer.Deserialize<UserDTO>(dataElement.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                    return JsonSerializer.Deserialize<UserDTO>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                var errorBody = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Failed to get user by email {Email}. Status: {Status}, Body: {Body}", email, response.StatusCode, errorBody);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by email {Email}", email);
            }
            return null;
        }
    }
}
