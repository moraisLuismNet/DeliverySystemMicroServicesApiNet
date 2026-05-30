using CartMicroServiceApiNet.Application.DTOs;
using CartMicroServiceApiNet.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace CartMicroServiceApiNet.IntegrationTests.Controllers
{
    public class CartControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly CustomWebApplicationFactory _factory;

        public CartControllerIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });
        }

        private string GenerateJwtToken(string email, string role)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, email),
                new Claim(ClaimTypes.Role, role)
            };

            var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("TestKey_AtLeast32CharactersLongForSecurity!"));
            var creds = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                key, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256);

            var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds);

            return new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(token);
        }

        private void SetAuthHeader(string email, string role = "User")
        {
            var token = GenerateJwtToken(email, role);
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        [Fact]
        public async Task GetAdmin_ReturnsOkResult()
        {
            SetAuthHeader("admin@test.com", "Admin");
            var email = "user_for_getadmin@test.com";
            var addDto = new CartItemAddDTO { MenuItemId = 1, Quantity = 2 };
            SetAuthHeader(email, "User");
            var addContent = new StringContent(
                JsonSerializer.Serialize(addDto),
                Encoding.UTF8,
                "application/json");
            await _client.PostAsync("/api/cart/items", addContent);

            SetAuthHeader("admin@test.com", "Admin");
            var response = await _client.GetAsync("/api/cart/admin");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<CartDTO>>>(
                json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            apiResponse.Should().NotBeNull();
            apiResponse!.Success.Should().BeTrue();
            apiResponse.Data.Should().NotBeNull();
            apiResponse.Data.Should().Contain(c => c.UserEmail == email);
        }

        [Fact]
        public async Task GetCart_ReturnsCartForCurrentUser()
        {
            var email = "getcart_user@test.com";
            SetAuthHeader(email, "User");

            var addDto = new CartItemAddDTO { MenuItemId = 1, Quantity = 2 };
            var addContent = new StringContent(
                JsonSerializer.Serialize(addDto),
                Encoding.UTF8,
                "application/json");
            await _client.PostAsync("/api/cart/items", addContent);

            var response = await _client.GetAsync("/api/cart");
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<CartDTO>>(
                json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            apiResponse.Should().NotBeNull();
            apiResponse!.Success.Should().BeTrue();
            apiResponse.Data.Should().NotBeNull();
            apiResponse.Data!.UserEmail.Should().Be(email);
        }

        [Fact]
        public async Task AddItemAndCheckout_Flow()
        {
            var email = "flow_user@test.com";
            SetAuthHeader(email, "User");

            var addDto = new CartItemAddDTO { MenuItemId = 1, Quantity = 3 };
            var addContent = new StringContent(
                JsonSerializer.Serialize(addDto),
                Encoding.UTF8,
                "application/json");

            var addResponse = await _client.PostAsync("/api/cart/items", addContent);
            addResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var addJson = await addResponse.Content.ReadAsStringAsync();
            var addApiResponse = JsonSerializer.Deserialize<ApiResponse<CartDTO>>(
                addJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            addApiResponse.Should().NotBeNull();
            addApiResponse!.Success.Should().BeTrue();
            addApiResponse.Data.Should().NotBeNull();
            addApiResponse.Data!.UserEmail.Should().Be(email);
            addApiResponse.Data.Items.Should().Contain(i => i.MenuItemId == 1 && i.Quantity == 3);

            var checkoutResponse = await _client.PostAsync("/api/cart/checkout", null);
            checkoutResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var checkoutJson = await checkoutResponse.Content.ReadAsStringAsync();
            var checkoutApiResponse = JsonSerializer.Deserialize<ApiResponse<CartDTO>>(
                checkoutJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            checkoutApiResponse.Should().NotBeNull();
            checkoutApiResponse!.Success.Should().BeTrue();
        }
    }
}
