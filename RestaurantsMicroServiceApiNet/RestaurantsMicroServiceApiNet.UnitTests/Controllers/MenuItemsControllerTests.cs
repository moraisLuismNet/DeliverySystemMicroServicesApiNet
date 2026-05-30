using Microsoft.AspNetCore.Mvc;
using Moq;
using RestaurantsMicroServiceApiNet.Application.DTOs;
using RestaurantsMicroServiceApiNet.Application.Interfaces;
using RestaurantsMicroServiceApiNet.Controllers;
using RestaurantsMicroServiceApiNet.Helpers;

namespace RestaurantsMicroServiceApiNet.UnitTests.Controllers;

public class MenuItemsControllerTests
{
    private readonly Mock<IMenuItemService> _serviceMock;
    private readonly ResponseHelper _responseHelper;
    private readonly MenuItemsController _controller;

    public MenuItemsControllerTests()
    {
        _serviceMock = new Mock<IMenuItemService>();
        _responseHelper = new ResponseHelper();
        _controller = new MenuItemsController(_serviceMock.Object, _responseHelper);
    }

    [Fact]
    public async Task GetByRestaurant_ReturnsOkResult()
    {
        var items = new List<MenuItemDTO>
        {
            new() { Id = 1, Name = "Item 1", RestaurantId = 1, Price = 10m },
            new() { Id = 2, Name = "Item 2", RestaurantId = 1, Price = 15m }
        };
        _serviceMock.Setup(s => s.GetByRestaurant(1)).ReturnsAsync(items);

        var result = await _controller.GetByRestaurant(1);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetAvailable_ReturnsOkResult()
    {
        var items = new List<MenuItemDTO>
        {
            new() { Id = 1, Name = "Available Item", RestaurantId = 1, Price = 10m, IsAvailable = true }
        };
        _serviceMock.Setup(s => s.GetAvailableByRestaurant(1)).ReturnsAsync(items);

        var result = await _controller.GetAvailable(1);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetById_WithExistingId_ReturnsOkResult()
    {
        var item = new MenuItemDTO { Id = 1, Name = "Test Item", Price = 12m };
        _serviceMock.Setup(s => s.GetById(1)).ReturnsAsync(item);

        var result = await _controller.GetById(1);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetById_WithNonExistingId_ReturnsNotFound()
    {
        _serviceMock.Setup(s => s.GetById(999)).ReturnsAsync((MenuItemDTO?)null);

        var result = await _controller.GetById(999);

        var notFoundResult = result.Result as NotFoundObjectResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult!.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task Create_WithValidData_ReturnsOk()
    {
        var dto = new CreateMenuItemDTO { Name = "New Item", Price = 10m, RestaurantId = 1, Category = "Main" };
        var created = new MenuItemDTO { Id = 1, Name = "New Item", Price = 10m, RestaurantId = 1 };
        _serviceMock.Setup(s => s.Add(dto)).ReturnsAsync(created);

        var result = await _controller.Create(dto);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }
}
