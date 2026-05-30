using Microsoft.Extensions.Logging;
using Moq;
using RestaurantsMicroServiceApiNet.Application.DTOs;
using RestaurantsMicroServiceApiNet.Application.Services;
using RestaurantsMicroServiceApiNet.Domain.Entities;
using RestaurantsMicroServiceApiNet.Domain.Interfaces;

namespace RestaurantsMicroServiceApiNet.UnitTests.Services;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _repoMock;
    private readonly Mock<ILogger<CategoryService>> _loggerMock;
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _repoMock = new Mock<ICategoryRepository>();
        _loggerMock = new Mock<ILogger<CategoryService>>();
        _service = new CategoryService(_repoMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsAllCategories()
    {
        var categories = new List<Category>
        {
            new() { Id = 1, Name = "C1", IsActive = true },
            new() { Id = 2, Name = "C2", IsActive = true }
        };
        _repoMock.Setup(r => r.GetAll()).ReturnsAsync(categories);

        var result = await _service.GetAll();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetById_WithExistingId_ReturnsCategory()
    {
        var category = new Category { Id = 1, Name = "Test Category", IsActive = true };
        _repoMock.Setup(r => r.GetById(1)).ReturnsAsync(category);

        var result = await _service.GetById(1);

        result.Should().NotBeNull();
        result!.Name.Should().Be("Test Category");
    }

    [Fact]
    public async Task GetById_WithNonExistingId_ReturnsNull()
    {
        _repoMock.Setup(r => r.GetById(999)).ReturnsAsync((Category?)null);

        var result = await _service.GetById(999);

        result.Should().BeNull();
    }

    [Fact]
    public async Task Add_WithValidData_CreatesAndReturnsCategory()
    {
        var dto = new CreateCategoryDTO { Name = "New Category", Description = "Desc" };
        _repoMock.Setup(r => r.Add(It.IsAny<Category>())).Returns(Task.CompletedTask);
        _repoMock.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var result = await _service.Add(dto);

        result.Should().NotBeNull();
        result!.Name.Should().Be("New Category");
        _repoMock.Verify(r => r.Add(It.IsAny<Category>()), Times.Once);
        _repoMock.Verify(r => r.Save(), Times.Once);
    }
}
