using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using OrdersMicroServiceApiNet.Application.DTOs;
using OrdersMicroServiceApiNet.Application.Interfaces;
using OrdersMicroServiceApiNet.Controllers;
using OrdersMicroServiceApiNet.Helpers;

namespace OrdersMicroServiceApiNet.UnitTests.Controllers;

public class OrdersControllerTests
{
    private readonly Mock<IOrderService> _mockOrderService;
    private readonly ResponseHelper _responseHelper;
    private readonly OrdersController _controller;

    public OrdersControllerTests()
    {
        _mockOrderService = new Mock<IOrderService>();
        _responseHelper = new ResponseHelper();
        _controller = new OrdersController(_mockOrderService.Object, _responseHelper);
    }

    private void SetAuthenticatedUser(string email, string role = "Customer")
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, email),
            new Claim(ClaimTypes.Role, role)
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }

    [Fact]
    public async Task GetMyOrders_ReturnsOkResult()
    {
        var userEmail = "user@test.com";
        var orders = new List<OrderDTO>
        {
            new OrderDTO { Id = 1, UserId = userEmail, Status = "Pending" }
        };

        SetAuthenticatedUser(userEmail);
        _mockOrderService.Setup(s => s.GetByUser(userEmail)).ReturnsAsync(orders);

        var result = await _controller.GetMyOrders();

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        var response = okResult.Value as ApiResponse<IEnumerable<OrderDTO>>;
        response.Should().NotBeNull();
        response!.Success.Should().BeTrue();
        response.Data.Should().BeEquivalentTo(orders);
    }

    [Fact]
    public async Task GetMyOrders_NotAuthenticated_ReturnsUnauthorized()
    {
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };

        var result = await _controller.GetMyOrders();

        var objectResult = result.Result as ObjectResult;
        objectResult.Should().NotBeNull();
        objectResult!.StatusCode.Should().Be(401);
    }

    [Fact]
    public async Task GetAll_ReturnsOkResult()
    {
        var orders = new List<OrderDTO>
        {
            new OrderDTO { Id = 1, UserId = "user1@test.com", Status = "Pending" },
            new OrderDTO { Id = 2, UserId = "user2@test.com", Status = "Confirmed" }
        };

        SetAuthenticatedUser("admin@test.com", "Admin");
        _mockOrderService.Setup(s => s.GetAll()).ReturnsAsync(orders);

        var result = await _controller.GetAll();

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        var response = okResult.Value as ApiResponse<IEnumerable<OrderDTO>>;
        response.Should().NotBeNull();
        response!.Success.Should().BeTrue();
        response.Data.Should().BeEquivalentTo(orders);
    }

    [Fact]
    public async Task GetById_WithExistingId_ReturnsOkResult()
    {
        var orderId = 1;
        var order = new OrderDTO { Id = orderId, UserId = "user@test.com", Status = "Pending" };

        SetAuthenticatedUser("user@test.com");
        _mockOrderService.Setup(s => s.GetById(orderId)).ReturnsAsync(order);

        var result = await _controller.GetById(orderId);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        var response = okResult.Value as ApiResponse<OrderDTO>;
        response.Should().NotBeNull();
        response!.Success.Should().BeTrue();
        response.Data.Should().BeEquivalentTo(order);
    }

    [Fact]
    public async Task GetById_WithNonExistingId_ReturnsNotFound()
    {
        var orderId = 999;

        SetAuthenticatedUser("user@test.com");
        _mockOrderService.Setup(s => s.GetById(orderId)).ReturnsAsync((OrderDTO?)null);

        var result = await _controller.GetById(orderId);

        var notFoundResult = result.Result as NotFoundObjectResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult!.StatusCode.Should().Be(404);
        var response = notFoundResult.Value as ApiResponse<OrderDTO>;
        response.Should().NotBeNull();
        response!.Success.Should().BeFalse();
    }

    [Fact]
    public async Task Create_WithValidData_ReturnsOk()
    {
        var userEmail = "user@test.com";
        var createDto = new CreateOrderDTO
        {
            RestaurantId = 1,
            DeliveryAddress = "123 Test St"
        };
        var createdOrder = new OrderDTO
        {
            Id = 1,
            UserId = userEmail,
            RestaurantId = 1,
            DeliveryAddress = "123 Test St",
            Status = "Pending"
        };

        SetAuthenticatedUser(userEmail);
        _mockOrderService.Setup(s => s.Create(userEmail, createDto)).ReturnsAsync(createdOrder);

        var result = await _controller.Create(createDto);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        var response = okResult.Value as ApiResponse<OrderDTO>;
        response.Should().NotBeNull();
        response!.Success.Should().BeTrue();
        response.Data.Should().BeEquivalentTo(createdOrder);
    }

    [Fact]
    public async Task Confirm_ReturnsOkResult()
    {
        var orderId = 1;
        var confirmedOrder = new OrderDTO
        {
            Id = orderId,
            UserId = "user@test.com",
            Status = "Confirmed"
        };

        SetAuthenticatedUser("user@test.com");
        _mockOrderService.Setup(s => s.Confirm(orderId)).ReturnsAsync(confirmedOrder);

        var result = await _controller.Confirm(orderId);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        var response = okResult.Value as ApiResponse<OrderDTO>;
        response.Should().NotBeNull();
        response!.Success.Should().BeTrue();
        response.Data.Should().BeEquivalentTo(confirmedOrder);
    }

    [Fact]
    public async Task Confirm_InvalidOrder_ReturnsBadRequest()
    {
        var orderId = 1;

        SetAuthenticatedUser("user@test.com");
        _mockOrderService.Setup(s => s.Confirm(orderId))
            .ThrowsAsync(new InvalidOperationException("Order cannot be confirmed"));

        var result = await _controller.Confirm(orderId);

        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult.Should().NotBeNull();
        badRequestResult!.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task Cancel_ReturnsOkResult()
    {
        var orderId = 1;
        var cancelledOrder = new OrderDTO
        {
            Id = orderId,
            UserId = "user@test.com",
            Status = "Cancelled"
        };

        SetAuthenticatedUser("user@test.com");
        _mockOrderService.Setup(s => s.Cancel(orderId)).ReturnsAsync(cancelledOrder);

        var result = await _controller.Cancel(orderId);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        var response = okResult.Value as ApiResponse<OrderDTO>;
        response.Should().NotBeNull();
        response!.Success.Should().BeTrue();
        response.Data.Should().BeEquivalentTo(cancelledOrder);
    }

        [Fact]
        public async Task Pay_ReturnsOkResult()
        {
            var orderId = 1;
            var paidOrder = new OrderDTO
            {
                Id = orderId,
                UserId = "user@test.com",
                Status = "Paid"
            };

            SetAuthenticatedUser("user@test.com");
            _mockOrderService.Setup(s => s.Pay(orderId)).ReturnsAsync(paidOrder);

            var result = await _controller.Pay(orderId);

            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);
            var response = okResult.Value as ApiResponse<OrderDTO>;
            response.Should().NotBeNull();
            response!.Success.Should().BeTrue();
            response.Data.Should().BeEquivalentTo(paidOrder);
        }

        [Fact]
        public async Task Pay_InvalidStatus_ReturnsBadRequest()
        {
            var orderId = 1;

            SetAuthenticatedUser("user@test.com");
            _mockOrderService.Setup(s => s.Pay(orderId))
                .ThrowsAsync(new InvalidOperationException("Order cannot be paid"));

            var result = await _controller.Pay(orderId);

            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(400);
        }

        [Fact]
        public void PaymentSuccess_ReturnsOkResult()
        {
            var result = _controller.PaymentSuccess(42);

            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);
            var response = okResult.Value as ApiResponse<object>;
            response.Should().NotBeNull();
            response!.Success.Should().BeTrue();
            response.Message.Should().Contain("#42");
        }

        [Fact]
        public void PaymentCancel_ReturnsOkResult()
        {
            var result = _controller.PaymentCancel(null);

            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);
            var response = okResult.Value as ApiResponse<object>;
            response.Should().NotBeNull();
            response!.Success.Should().BeTrue();
        }

        [Fact]
        public async Task Cancel_AlreadyCancelled_ReturnsBadRequest()
    {
        var orderId = 1;

        SetAuthenticatedUser("user@test.com");
        _mockOrderService.Setup(s => s.Cancel(orderId))
            .ThrowsAsync(new InvalidOperationException("Order cannot be cancelled"));

        var result = await _controller.Cancel(orderId);

        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult.Should().NotBeNull();
        badRequestResult!.StatusCode.Should().Be(400);
    }
}
