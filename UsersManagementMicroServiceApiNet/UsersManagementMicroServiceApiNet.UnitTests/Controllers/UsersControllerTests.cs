using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using UsersManagementMicroServiceApiNet.Application;
using UsersManagementMicroServiceApiNet.Controllers;
using UsersManagementMicroServiceApiNet.Helpers;

namespace UsersManagementMicroServiceApiNet.UnitTests.Controllers;

public class UsersControllerTests
{
    private readonly Mock<IUserService> _userServiceMock = new();
    private readonly ResponseHelper _responseHelper = new();
    private readonly UsersController _controller;

    public UsersControllerTests()
    {
        _controller = new UsersController(_userServiceMock.Object, _responseHelper);
    }

    [Fact]
    public async Task GetAll_ReturnsOkResult()
    {
        var users = new List<UserDTO>
        {
            new() { Email = "user1@test.com", Name = "User 1", Role = "Customer", IsActive = true },
            new() { Email = "user2@test.com", Name = "User 2", Role = "Admin", IsActive = true }
        };
        _userServiceMock.Setup(x => x.GetAll()).ReturnsAsync(users);

        var result = await _controller.GetAll();

        var okResult = result.Result as ObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        var apiResponse = okResult.Value as ApiResponse<IEnumerable<UserDTO>>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByEmail_WithExistingUser_ReturnsOkResult()
    {
        var email = "test@test.com";
        var userDto = new UserDTO { Email = email, Name = "Test User", Role = "Customer", IsActive = true };
        _userServiceMock.Setup(x => x.GetUserByEmail(email)).ReturnsAsync(userDto);

        var result = await _controller.GetByEmail(email);

        var okResult = result.Result as ObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        var apiResponse = okResult.Value as ApiResponse<UserDTO>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data!.Email.Should().Be(email);
    }

    [Fact]
    public async Task GetByEmail_WithNonExistingUser_ReturnsNotFound()
    {
        var email = "nonexistent@test.com";
        _userServiceMock.Setup(x => x.GetUserByEmail(email)).ReturnsAsync((UserDTO?)null);

        var result = await _controller.GetByEmail(email);

        var notFoundResult = result.Result as ObjectResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult!.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task Delete_WithValidEmail_ReturnsOkResult()
    {
        var email = "test@test.com";
        var userDto = new UserDTO { Email = email, Name = "Test User", Role = "Customer", IsActive = true };
        _userServiceMock.Setup(x => x.Delete(email)).ReturnsAsync(userDto);

        var result = await _controller.Delete(email);

        var okResult = result.Result as ObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        var apiResponse = okResult.Value as ApiResponse<UserDTO>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
    }
}
