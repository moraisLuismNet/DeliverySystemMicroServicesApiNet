using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using UsersManagementMicroServiceApiNet.Application;
using UsersManagementMicroServiceApiNet.Helpers;

namespace UsersManagementMicroServiceApiNet.IntegrationTests;

public class AuthControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public AuthControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_WithValidData_ReturnsOk()
    {
        var uniqueEmail = $"user_{Guid.NewGuid():N}@test.com";
        var registerDto = new UserRegisterDTO
        {
            Email = uniqueEmail,
            Name = "Test User",
            Password = "Password123!",
            PhoneNumber = "123456789"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/register", registerDto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadFromJsonAsync<ApiResponse<UserDTO>>();
        content.Should().NotBeNull();
        content!.Success.Should().BeTrue();
        content.Data.Should().NotBeNull();
        content.Data!.Email.Should().Be(uniqueEmail);
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsBadRequest()
    {
        var uniqueEmail = $"dup_{Guid.NewGuid():N}@test.com";
        var registerDto = new UserRegisterDTO
        {
            Email = uniqueEmail,
            Name = "Duplicate User",
            Password = "Password123!",
            PhoneNumber = "123456789"
        };

        var firstResponse = await _client.PostAsJsonAsync("/api/auth/register", registerDto);
        firstResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var secondResponse = await _client.PostAsJsonAsync("/api/auth/register", registerDto);

        secondResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsToken()
    {
        var uniqueEmail = $"login_{Guid.NewGuid():N}@test.com";
        var password = "Password123!";

        var registerDto = new UserRegisterDTO
        {
            Email = uniqueEmail,
            Name = "Login Test User",
            Password = password,
            PhoneNumber = "123456789"
        };

        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", registerDto);
        registerResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var loginDto = new UserLoginDTO
        {
            Email = uniqueEmail,
            Password = password
        };

        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginDto);

        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await loginResponse.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDTO>>();
        content.Should().NotBeNull();
        content!.Success.Should().BeTrue();
        content.Data.Should().NotBeNull();
        content.Data!.Token.Should().NotBeNullOrEmpty();
        content.Data.User.Email.Should().Be(uniqueEmail);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        var loginDto = new UserLoginDTO
        {
            Email = $"nonexistent_{Guid.NewGuid():N}@test.com",
            Password = "WrongPassword123!"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/login", loginDto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private async Task<string> GetAuthToken()
    {
        var email = $"int_{Guid.NewGuid():N}@test.com";
        var registerDto = new UserRegisterDTO
        {
            Email = email,
            Name = "Integration User",
            Password = "Password123!",
            PhoneNumber = "123456789"
        };
        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", registerDto);
        registerResponse.EnsureSuccessStatusCode();

        var loginDto = new UserLoginDTO { Email = email, Password = "Password123!" };
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginDto);
        var content = await loginResponse.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDTO>>();
        return content!.Data!.Token;
    }

    [Fact]
    public async Task ResetSession_Unauthenticated_ReturnsUnauthorized()
    {
        var dto = new { sessionId = "test-session" };
        var response = await _client.PostAsJsonAsync("/api/auth/session/reset", dto);
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetQrCode_Unauthenticated_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/auth/qr/test-session");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
