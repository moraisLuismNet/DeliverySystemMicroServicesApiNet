using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using RestaurantsMicroServiceApiNet.Application.DTOs;
using RestaurantsMicroServiceApiNet.Helpers;

namespace RestaurantsMicroServiceApiNet.IntegrationTests;

public class MenuItemsControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public MenuItemsControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private string GenerateJwtToken(string email, string role)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, email),
            new Claim(ClaimTypes.Role, role)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("TestKey_AtLeast32CharactersLongForSecurity!"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private void SetAuthHeader(string role = "Admin")
    {
        var token = GenerateJwtToken("admin@test.com", role);
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    [Fact]
    public async Task GetByRestaurant_ReturnsOkResult()
    {
        var response = await _client.GetAsync("/api/menuitems/byRestaurant/1");
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<MenuItemDTO>>>();
        Assert.NotNull(result);
        Assert.True(result.Success);
    }

    [Fact]
    public async Task CreateAndGetMenuItem_Flow()
    {
        SetAuthHeader();
        var dto = new CreateMenuItemDTO
        {
            Name = "Test Menu Item",
            Description = "Test Description",
            Price = 9.99m,
            Category = "Main",
            RestaurantId = 1,
            Stock = 10
        };

        var response = await _client.PostAsJsonAsync("/api/menuitems", dto);
        Assert.True(response.IsSuccessStatusCode);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<MenuItemDTO>>();
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(dto.Name, result.Data.Name);
    }
}
