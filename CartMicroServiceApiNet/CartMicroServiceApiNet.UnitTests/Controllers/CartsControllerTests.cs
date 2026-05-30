using CartMicroServiceApiNet.Application.DTOs;
using CartMicroServiceApiNet.Application.Interfaces;
using CartMicroServiceApiNet.Controllers;
using CartMicroServiceApiNet.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;

namespace CartMicroServiceApiNet.UnitTests.Controllers
{
    public class CartControllerTests
    {
        private readonly Mock<ICartService> _cartServiceMock;
        private readonly ResponseHelper _responseHelper;
        private readonly CartController _controller;

        public CartControllerTests()
        {
            _cartServiceMock = new Mock<ICartService>();
            _responseHelper = new ResponseHelper();
            _controller = new CartController(_cartServiceMock.Object, _responseHelper);
        }

        private void SetUser(string email, string role = "User")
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
        public async Task GetCart_ReturnsOkResult()
        {
            SetUser("user@test.com");
            var cart = new CartDTO { Id = 1, UserEmail = "user@test.com" };
            _cartServiceMock.Setup(s => s.GetCartByEmail("user@test.com")).ReturnsAsync(cart);

            var result = await _controller.GetCart();

            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);
            var response = okResult.Value as ApiResponse<CartDTO>;
            response.Should().NotBeNull();
            response!.Success.Should().BeTrue();
            response.Data.Should().Be(cart);
        }

        [Fact]
        public async Task GetAdmin_ReturnsOkResult()
        {
            SetUser("admin@test.com", "Admin");
            var carts = new List<CartDTO> { new CartDTO { Id = 1, UserEmail = "user@test.com" } };
            _cartServiceMock.Setup(s => s.GetAll()).ReturnsAsync(carts);

            var result = await _controller.GetAdmin();

            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);
            var response = okResult.Value as ApiResponse<IEnumerable<CartDTO>>;
            response.Should().NotBeNull();
            response!.Success.Should().BeTrue();
            response.Data.Should().BeEquivalentTo(carts);
        }

        [Fact]
        public async Task AddItem_ReturnsOkResult()
        {
            SetUser("user@test.com");
            var dto = new CartItemAddDTO { MenuItemId = 1, Quantity = 2 };
            var cart = new CartDTO { Id = 1, UserEmail = "user@test.com" };
            _cartServiceMock.Setup(s => s.AddItemToCart("user@test.com", dto)).ReturnsAsync(cart);

            var result = await _controller.AddItem(dto);

            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);
            var response = okResult.Value as ApiResponse<CartDTO>;
            response.Should().NotBeNull();
            response!.Success.Should().BeTrue();
        }

        [Fact]
        public async Task RemoveItem_ReturnsOkResult()
        {
            SetUser("user@test.com");
            var cart = new CartDTO { Id = 1, UserEmail = "user@test.com" };
            _cartServiceMock.Setup(s => s.RemoveCartItem("user@test.com", 1)).ReturnsAsync(cart);

            var result = await _controller.RemoveItem(1);

            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);
            var response = okResult.Value as ApiResponse<CartDTO>;
            response.Should().NotBeNull();
            response!.Success.Should().BeTrue();
        }

        [Fact]
        public async Task ClearCart_ReturnsOkResult()
        {
            SetUser("user@test.com");
            _cartServiceMock.Setup(s => s.ClearCart("user@test.com")).Returns(Task.CompletedTask);

            var result = await _controller.ClearCart();

            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);
            var response = okResult.Value as ApiResponse<object>;
            response.Should().NotBeNull();
            response!.Success.Should().BeTrue();
        }

        [Fact]
        public async Task Checkout_ReturnsOkResult()
        {
            SetUser("user@test.com");
            var cart = new CartDTO { Id = 1, UserEmail = "user@test.com" };
            _cartServiceMock.Setup(s => s.CheckoutAsync("user@test.com")).ReturnsAsync(cart);

            var result = await _controller.Checkout();

            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);
            var response = okResult.Value as ApiResponse<CartDTO>;
            response.Should().NotBeNull();
            response!.Success.Should().BeTrue();
        }
    }
}
