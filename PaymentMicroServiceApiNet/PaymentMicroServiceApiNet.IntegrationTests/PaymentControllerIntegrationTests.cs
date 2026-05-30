using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using PaymentMicroServiceApiNet.Helpers;

namespace PaymentMicroServiceApiNet.IntegrationTests;

public class PaymentControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public PaymentControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PaymentSuccess_ReturnsOkResult()
    {
        var response = await _client.GetAsync("/api/Payment/success?session_id=cs_test_123");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
    }

    [Fact]
    public async Task PaymentCancel_ReturnsOkResult()
    {
        var response = await _client.GetAsync("/api/Payment/cancel");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
    }
}
