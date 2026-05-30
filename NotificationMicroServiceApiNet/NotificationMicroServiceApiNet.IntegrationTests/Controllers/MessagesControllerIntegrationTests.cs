using FluentAssertions;
using NotificationMicroServiceApiNet.Helpers;
using System.Net.Http.Json;
using System.Text.Json;

namespace NotificationMicroServiceApiNet.IntegrationTests.Controllers
{
    public class MessagesControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public MessagesControllerIntegrationTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetMessages_ReturnsOkResult()
        {
            var response = await _client.GetAsync("/api/messages");

            response.EnsureSuccessStatusCode();
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<System.Collections.Generic.List<JsonElement>>>(
                content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            apiResponse.Should().NotBeNull();
            apiResponse!.Success.Should().BeTrue();
            apiResponse.Data.Should().NotBeNull();
        }

        [Fact]
        public async Task CreateEmailAndVerify_Flow()
        {
            var dto = new
            {
                type = "email",
                toEmail = "integration@test.com",
                subject = "Integration Test",
                body = "Hello from integration test!"
            };

            var postResponse = await _client.PostAsJsonAsync("/api/messages", dto);

            postResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);

            var postContent = await postResponse.Content.ReadAsStringAsync();
            var postApiResponse = JsonSerializer.Deserialize<ApiResponse<object>>(
                postContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            postApiResponse.Should().NotBeNull();
            postApiResponse!.Success.Should().BeTrue();
            postApiResponse.Message.Should().Be("Email queued successfully");

            var getResponse = await _client.GetAsync("/api/messages");
            getResponse.EnsureSuccessStatusCode();

            var getContent = await getResponse.Content.ReadAsStringAsync();
            var getApiResponse = JsonSerializer.Deserialize<ApiResponse<System.Collections.Generic.List<JsonElement>>>(
                getContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            getApiResponse.Should().NotBeNull();
            getApiResponse!.Success.Should().BeTrue();
            getApiResponse.Data.Should().NotBeNull();
            getApiResponse.Data!.Should().Contain(e =>
                e.GetProperty("type").GetString() == "email" &&
                e.GetProperty("toEmail").GetString() == "integration@test.com");
        }
    }
}
