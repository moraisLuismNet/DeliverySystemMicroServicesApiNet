using Microsoft.Extensions.Logging;
using Moq;
using RestaurantsMicroServiceApiNet.Application.DTOs;
using RestaurantsMicroServiceApiNet.Application.Services;
using RestaurantsMicroServiceApiNet.Domain.Entities;
using RestaurantsMicroServiceApiNet.Domain.Interfaces;

namespace RestaurantsMicroServiceApiNet.UnitTests.Services;

public class RestaurantServiceTests
{
    private readonly Mock<IRestaurantRepository> _repoMock;
    private readonly Mock<ILogger<RestaurantService>> _loggerMock;
    private readonly RestaurantService _service;

    public RestaurantServiceTests()
    {
        _repoMock = new Mock<IRestaurantRepository>();
        _loggerMock = new Mock<ILogger<RestaurantService>>();
        _service = new RestaurantService(_repoMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsAllRestaurants()
    {
        var restaurants = new List<Restaurant>
        {
            new() { Id = 1, Name = "R1", IsActive = true },
            new() { Id = 2, Name = "R2", IsActive = true }
        };
        _repoMock.Setup(r => r.GetAll()).ReturnsAsync(restaurants);

        var result = await _service.GetAll();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetById_WithExistingId_ReturnsRestaurant()
    {
        var restaurant = new Restaurant { Id = 1, Name = "Test Restaurant", IsActive = true };
        _repoMock.Setup(r => r.GetById(1)).ReturnsAsync(restaurant);

        var result = await _service.GetById(1);

        result.Should().NotBeNull();
        result!.Name.Should().Be("Test Restaurant");
    }

    [Fact]
    public async Task GetById_WithNonExistingId_ReturnsNull()
    {
        _repoMock.Setup(r => r.GetById(999)).ReturnsAsync((Restaurant?)null);

        var result = await _service.GetById(999);

        result.Should().BeNull();
    }

    [Fact]
    public async Task Add_WithValidData_CreatesAndReturnsRestaurant()
    {
        var dto = new CreateRestaurantDTO { Name = "New Restaurant", Description = "Desc", Address = "Addr", Phone = "123" };
        _repoMock.Setup(r => r.Add(It.IsAny<Restaurant>())).Returns(Task.CompletedTask);
        _repoMock.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var result = await _service.Add(dto);

        result.Should().NotBeNull();
        result!.Name.Should().Be("New Restaurant");
        _repoMock.Verify(r => r.Add(It.IsAny<Restaurant>()), Times.Once);
        _repoMock.Verify(r => r.Save(), Times.Once);
    }
}
