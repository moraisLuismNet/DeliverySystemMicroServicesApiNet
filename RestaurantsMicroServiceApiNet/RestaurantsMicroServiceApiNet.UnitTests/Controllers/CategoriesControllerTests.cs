using Microsoft.AspNetCore.Mvc;
using Moq;
using RestaurantsMicroServiceApiNet.Application.DTOs;
using RestaurantsMicroServiceApiNet.Application.Interfaces;
using RestaurantsMicroServiceApiNet.Controllers;
using RestaurantsMicroServiceApiNet.Helpers;

namespace RestaurantsMicroServiceApiNet.UnitTests.Controllers;

public class CategoriesControllerTests
{
    private readonly Mock<ICategoryService> _serviceMock;
    private readonly ResponseHelper _responseHelper;
    private readonly CategoriesController _controller;

    public CategoriesControllerTests()
    {
        _serviceMock = new Mock<ICategoryService>();
        _responseHelper = new ResponseHelper();
        _controller = new CategoriesController(_serviceMock.Object, _responseHelper);
    }

    [Fact]
    public async Task GetAll_ReturnsOkResult()
    {
        var categories = new List<CategoryDTO>
        {
            new() { Id = 1, Name = "Category 1", IsActive = true },
            new() { Id = 2, Name = "Category 2", IsActive = true }
        };
        _serviceMock.Setup(s => s.GetAll()).ReturnsAsync(categories);

        var result = await _controller.GetAll();

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetActive_ReturnsOkResult()
    {
        var categories = new List<CategoryDTO>
        {
            new() { Id = 1, Name = "Active Category", IsActive = true }
        };
        _serviceMock.Setup(s => s.GetActive()).ReturnsAsync(categories);

        var result = await _controller.GetActive();

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetById_WithExistingId_ReturnsOkResult()
    {
        var category = new CategoryDTO { Id = 1, Name = "Test Category", IsActive = true };
        _serviceMock.Setup(s => s.GetById(1)).ReturnsAsync(category);

        var result = await _controller.GetById(1);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetById_WithNonExistingId_ReturnsNotFound()
    {
        _serviceMock.Setup(s => s.GetById(999)).ReturnsAsync((CategoryDTO?)null);

        var result = await _controller.GetById(999);

        var notFoundResult = result.Result as NotFoundObjectResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult!.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task Create_WithValidData_ReturnsOk()
    {
        var dto = new CreateCategoryDTO { Name = "New Category", Description = "Desc" };
        var created = new CategoryDTO { Id = 1, Name = "New Category", IsActive = true };
        _serviceMock.Setup(s => s.Add(dto)).ReturnsAsync(created);

        var result = await _controller.Create(dto);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }
}
