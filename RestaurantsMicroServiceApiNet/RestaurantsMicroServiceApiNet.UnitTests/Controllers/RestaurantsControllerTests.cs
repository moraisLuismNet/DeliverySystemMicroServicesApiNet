using Microsoft.AspNetCore.Mvc;
using Moq;
using RestaurantsMicroServiceApiNet.Application.DTOs;
using RestaurantsMicroServiceApiNet.Application.Interfaces;
using RestaurantsMicroServiceApiNet.Controllers;
using RestaurantsMicroServiceApiNet.Helpers;

namespace RestaurantsMicroServiceApiNet.UnitTests.Controllers;

public class RestaurantsControllerTests
{
    private readonly Mock<IRestaurantService> _serviceMock;
    private readonly ResponseHelper _responseHelper;
    private readonly RestaurantsController _controller;

    public RestaurantsControllerTests()
    {
        _serviceMock = new Mock<IRestaurantService>();
        _responseHelper = new ResponseHelper();
        _controller = new RestaurantsController(_serviceMock.Object, _responseHelper);
    }

    [Fact]
    public async Task GetAll_ReturnsOkResult()
    {
        var restaurants = new List<RestaurantDTO>
        {
            new() { Id = 1, Name = "Restaurant 1", IsActive = true },
            new() { Id = 2, Name = "Restaurant 2", IsActive = true }
        };
        _serviceMock.Setup(s => s.GetAll()).ReturnsAsync(restaurants);

        var result = await _controller.GetAll();

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetActive_ReturnsOkResult()
    {
        var restaurants = new List<RestaurantDTO>
        {
            new() { Id = 1, Name = "Active Restaurant", IsActive = true }
        };
        _serviceMock.Setup(s => s.GetActive()).ReturnsAsync(restaurants);

        var result = await _controller.GetActive();

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetById_WithExistingId_ReturnsOkResult()
    {
        var restaurant = new RestaurantDTO { Id = 1, Name = "Test Restaurant", IsActive = true };
        _serviceMock.Setup(s => s.GetById(1)).ReturnsAsync(restaurant);

        var result = await _controller.GetById(1);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetById_WithNonExistingId_ReturnsNotFound()
    {
        _serviceMock.Setup(s => s.GetById(999)).ReturnsAsync((RestaurantDTO?)null);

        var result = await _controller.GetById(999);

        var notFoundResult = result.Result as NotFoundObjectResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult!.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task Create_WithValidData_ReturnsOk()
    {
        var dto = new CreateRestaurantDTO { Name = "New Restaurant", Description = "Desc" };
        var created = new RestaurantDTO { Id = 1, Name = "New Restaurant", IsActive = true };
        _serviceMock.Setup(s => s.Add(dto)).ReturnsAsync(created);

        var result = await _controller.Create(dto);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task Create_WithValidData_ReturnsCreatedRestaurant()
    {
        var dto = new CreateRestaurantDTO { Name = "New Restaurant", Description = "Desc" };
        var created = new RestaurantDTO { Id = 1, Name = "New Restaurant", IsActive = true };
        _serviceMock.Setup(s => s.Add(dto)).ReturnsAsync(created);

        var result = await _controller.Create(dto);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        var response = okResult!.Value as ApiResponse<RestaurantDTO>;
        response.Should().NotBeNull();
        response!.Data.Should().NotBeNull();
        response.Data!.Name.Should().Be("New Restaurant");
    }
}
