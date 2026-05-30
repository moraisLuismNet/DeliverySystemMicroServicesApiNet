using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using UsersManagementMicroServiceApiNet.Application;
using UsersManagementMicroServiceApiNet.Controllers;
using UsersManagementMicroServiceApiNet.Helpers;

using UsersManagementMicroServiceApiNet.Application.Interfaces;

namespace UsersManagementMicroServiceApiNet.UnitTests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IUserService> _userServiceMock = new();
    private readonly Mock<ITokenService> _tokenServiceMock = new();
    private readonly Mock<IOpenWAService> _openwaServiceMock = new();
    private readonly ResponseHelper _responseHelper = new();
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _controller = new AuthController(_userServiceMock.Object, _tokenServiceMock.Object, _openwaServiceMock.Object, _responseHelper);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsOkResult()
    {
        var dto = new UserLoginDTO { Email = "test@test.com", Password = "password123" };
        var response = new LoginResponseDTO
        {
            Token = "jwt-token",
            User = new UserDTO { Email = "test@test.com", Name = "Test" },
            Expiration = DateTime.UtcNow.AddHours(24)
        };
        _tokenServiceMock.Setup(x => x.GenerateToken(dto)).ReturnsAsync(response);

        var result = await _controller.Login(dto);

        var okResult = result.Result as ObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        var apiResponse = okResult.Value as ApiResponse<LoginResponseDTO>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().NotBeNull();
        apiResponse.Data!.Token.Should().Be("jwt-token");
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        var dto = new UserLoginDTO { Email = "wrong@test.com", Password = "wrongpass" };
        _tokenServiceMock.Setup(x => x.GenerateToken(dto)).ReturnsAsync((LoginResponseDTO?)null);

        var result = await _controller.Login(dto);

        var statusCodeResult = result.Result as ObjectResult;
        statusCodeResult.Should().NotBeNull();
        statusCodeResult!.StatusCode.Should().Be(401);
    }

    [Fact]
    public async Task Register_WithValidData_ReturnsOkResult()
    {
        var dto = new UserRegisterDTO { Email = "new@test.com", Name = "New User", Password = "password123" };
        var userDto = new UserDTO { Email = "new@test.com", Name = "New User", Role = "Customer", IsActive = true };
        _userServiceMock.Setup(x => x.Add(dto)).ReturnsAsync(userDto);

        var result = await _controller.Register(dto);

        var okResult = result.Result as ObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        var apiResponse = okResult.Value as ApiResponse<UserDTO>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
    }

    [Fact]
    public async Task Register_WithExistingEmail_ReturnsBadRequest()
    {
        var dto = new UserRegisterDTO { Email = "existing@test.com", Name = "Existing", Password = "password123" };
        _userServiceMock.Setup(x => x.Add(dto)).ReturnsAsync((UserDTO?)null);

        var result = await _controller.Register(dto);

        var badRequestResult = result.Result as ObjectResult;
        badRequestResult.Should().NotBeNull();
        badRequestResult!.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task ChangePassword_WithValidData_ReturnsOkResult()
    {
        var email = "test@test.com";
        var dto = new ChangePasswordDTO { CurrentPassword = "oldpass", NewPassword = "newpass123" };

        var claims = new[] { new Claim(ClaimTypes.Name, email) };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };

        _userServiceMock.Setup(x => x.ChangePassword(email, dto)).ReturnsAsync(true);

        var result = await _controller.ChangePassword(dto);

        var okResult = result.Result as ObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task ResetSession_WithValidSession_ReturnsOkResult()
    {
        var dto = new ResetSessionDTO { SessionId = "test-session" };
        var claims = new[] { new Claim(ClaimTypes.Name, "admin@test.com") };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };

        _openwaServiceMock.Setup(x => x.ResetSession("test-session")).ReturnsAsync(true);

        var result = await _controller.ResetSession(dto);

        var okResult = result.Result as ObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task ResetSession_WithInvalidSession_ReturnsBadRequest()
    {
        var dto = new ResetSessionDTO { SessionId = "invalid-session" };
        var claims = new[] { new Claim(ClaimTypes.Name, "admin@test.com") };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };

        _openwaServiceMock.Setup(x => x.ResetSession("invalid-session")).ReturnsAsync(false);

        var result = await _controller.ResetSession(dto);

        var badRequestResult = result.Result as ObjectResult;
        badRequestResult.Should().NotBeNull();
        badRequestResult!.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task GetQrCode_WithValidSession_ReturnsOkResult()
    {
        var claims = new[] { new Claim(ClaimTypes.Name, "admin@test.com") };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };

        _openwaServiceMock.Setup(x => x.GetQrCode("test-session")).ReturnsAsync("data:image/png;base64,abc123");

        var result = await _controller.GetQrCode("test-session");

        var okResult = result.Result as ObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetQrCode_WithInvalidSession_ReturnsNotFound()
    {
        var claims = new[] { new Claim(ClaimTypes.Name, "admin@test.com") };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };

        _openwaServiceMock.Setup(x => x.GetQrCode("invalid-session")).ReturnsAsync((string?)null);

        var result = await _controller.GetQrCode("invalid-session");

        var notFoundResult = result.Result as ObjectResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult!.StatusCode.Should().Be(404);
    }
}
