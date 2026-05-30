using Microsoft.AspNetCore.Mvc;
using RestaurantsMicroServiceApiNet.Controllers;
using RestaurantsMicroServiceApiNet.Helpers;

namespace RestaurantsMicroServiceApiNet.UnitTests.Controllers;

public class BaseControllerTests
{
    private readonly ResponseHelper _responseHelper;
    private readonly TestController _controller;

    public BaseControllerTests()
    {
        _responseHelper = new ResponseHelper();
        _controller = new TestController(_responseHelper);
    }

    [Fact]
    public async Task ExecuteAsync_WithNonNullResult_ReturnsOk()
    {
        var data = "test data";
        var result = await _controller.TestExecuteAsync(() => Task.FromResult<string?>(data));

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task ExecuteAsync_WithNullResult_ReturnsNotFound()
    {
        var result = await _controller.TestExecuteAsync(() => Task.FromResult<string?>(null));

        var notFoundResult = result.Result as NotFoundObjectResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult!.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task ExecuteValueAsync_ReturnsOk()
    {
        var result = await _controller.TestExecuteValueAsync(() => Task.FromResult(42));

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }
}

public class TestController : BaseController
{
    public TestController(ResponseHelper responseHelper) : base(responseHelper) { }

    public async Task<ActionResult<ApiResponse<string>>> TestExecuteAsync(Func<Task<string?>> action)
    {
        return await ExecuteAsync(action);
    }

    public async Task<ActionResult<ApiResponse<int>>> TestExecuteValueAsync(Func<Task<int>> action)
    {
        return await ExecuteValueAsync(action);
    }
}
