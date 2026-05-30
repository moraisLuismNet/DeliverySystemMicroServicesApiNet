using Microsoft.Extensions.Logging;
using Moq;
using RestaurantsMicroServiceApiNet.Application.DTOs;
using RestaurantsMicroServiceApiNet.Application.Services;
using RestaurantsMicroServiceApiNet.Domain.Entities;
using RestaurantsMicroServiceApiNet.Domain.Interfaces;

namespace RestaurantsMicroServiceApiNet.UnitTests.Services;

public class MenuItemServiceTests
{
    private readonly Mock<IMenuItemRepository> _repoMock;
    private readonly Mock<ILogger<MenuItemService>> _loggerMock;
    private readonly MenuItemService _service;

    public MenuItemServiceTests()
    {
        _repoMock = new Mock<IMenuItemRepository>();
        _loggerMock = new Mock<ILogger<MenuItemService>>();
        _service = new MenuItemService(_repoMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetByRestaurant_ReturnsMenuItems()
    {
        var items = new List<MenuItem>
        {
            new() { Id = 1, Name = "Item 1", RestaurantId = 1, Price = 10m, IsAvailable = true },
            new() { Id = 2, Name = "Item 2", RestaurantId = 1, Price = 15m, IsAvailable = true }
        };
        _repoMock.Setup(r => r.GetByRestaurant(1)).ReturnsAsync(items);

        var result = await _service.GetByRestaurant(1);

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetById_WithExistingId_ReturnsMenuItem()
    {
        var item = new MenuItem { Id = 1, Name = "Test Item", RestaurantId = 1, Price = 10m };
        _repoMock.Setup(r => r.GetById(1)).ReturnsAsync(item);

        var result = await _service.GetById(1);

        result.Should().NotBeNull();
        result!.Name.Should().Be("Test Item");
    }

    [Fact]
    public async Task GetById_WithNonExistingId_ReturnsNull()
    {
        _repoMock.Setup(r => r.GetById(999)).ReturnsAsync((MenuItem?)null);

        var result = await _service.GetById(999);

        result.Should().BeNull();
    }

    [Fact]
    public async Task Add_WithValidData_CreatesAndReturnsMenuItem()
    {
        var dto = new CreateMenuItemDTO { Name = "New Item", Price = 12m, RestaurantId = 1, Category = "Main" };
        _repoMock.Setup(r => r.Add(It.IsAny<MenuItem>())).Returns(Task.CompletedTask);
        _repoMock.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var result = await _service.Add(dto);

        result.Should().NotBeNull();
        result!.Name.Should().Be("New Item");
        _repoMock.Verify(r => r.Add(It.IsAny<MenuItem>()), Times.Once);
        _repoMock.Verify(r => r.Save(), Times.Once);
    }
}
