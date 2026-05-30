using CartMicroServiceApiNet.Application.DTOs;
using CartMicroServiceApiNet.Application.Interfaces;
using CartMicroServiceApiNet.Application.Mappings;
using CartMicroServiceApiNet.Application.Services;
using CartMicroServiceApiNet.Domain.Entities;
using CartMicroServiceApiNet.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace CartMicroServiceApiNet.UnitTests.Services
{
    public class CartServiceTests
    {
        private readonly Mock<ICartRepository> _cartRepoMock;
        private readonly Mock<ICartItemRepository> _cartItemRepoMock;
        private readonly Mock<IProductService> _productServiceMock;
        private readonly CartService _cartService;

        public CartServiceTests()
        {
            _cartRepoMock = new Mock<ICartRepository>();
            _cartItemRepoMock = new Mock<ICartItemRepository>();
            _productServiceMock = new Mock<IProductService>();
            _cartService = new CartService(
                _cartRepoMock.Object,
                _cartItemRepoMock.Object,
                _productServiceMock.Object);
        }

        [Fact]
        public async Task GetCartByEmail_WithExistingCart_ReturnsCart()
        {
            var email = "user@test.com";
            var cart = new Cart { Id = 1, UserEmail = email, TotalPrice = 50, Enabled = true };
            _cartRepoMock.Setup(r => r.GetCartByUserEmail(email, true)).ReturnsAsync(cart);
            _productServiceMock.Setup(p => p.EnrichCartDTO(It.IsAny<CartDTO>())).Returns(Task.CompletedTask);

            var result = await _cartService.GetCartByEmail(email);

            result.Should().NotBeNull();
            result!.UserEmail.Should().Be(email);
            result.TotalPrice.Should().Be(50);
        }

        [Fact]
        public async Task GetCartByEmail_WithNoCart_ReturnsNull()
        {
            var email = "nonexistent@test.com";
            _cartRepoMock.Setup(r => r.GetCartByUserEmail(email, true)).ReturnsAsync((Cart?)null);

            var result = await _cartService.GetCartByEmail(email);

            result.Should().BeNull();
        }

        [Fact]
        public async Task AddItemToCart_WithValidData_ReturnsCart()
        {
            var email = "user@test.com";
            var dto = new CartItemAddDTO { MenuItemId = 1, Quantity = 2 };
            var menuItem = new MenuItemDTO { Id = 1, Name = "Burger", Price = 10, Stock = 10 };
            _cartRepoMock.Setup(r => r.GetCartByUserEmail(email, true)).ReturnsAsync((Cart?)null);
            _productServiceMock.Setup(p => p.GetProductById(1)).ReturnsAsync(menuItem);
            _cartItemRepoMock.Setup(r => r.GetByCartAndMenuItem(It.IsAny<int>(), 1)).ReturnsAsync((CartItem?)null);

            var result = await _cartService.AddItemToCart(email, dto);

            result.Should().NotBeNull();
            result!.UserEmail.Should().Be(email);
            _cartRepoMock.Verify(r => r.Add(It.Is<Cart>(c => c.UserEmail == email)), Times.Once);
            _cartItemRepoMock.Verify(r => r.Add(It.IsAny<CartItem>()), Times.Once);
        }

        [Fact]
        public async Task AddItemToCart_WithInsufficientStock_ThrowsInvalidOperation()
        {
            var email = "user@test.com";
            var dto = new CartItemAddDTO { MenuItemId = 1, Quantity = 10 };
            var menuItem = new MenuItemDTO { Id = 1, Name = "Burger", Price = 10, Stock = 3 };
            _cartRepoMock.Setup(r => r.GetCartByUserEmail(email, true)).ReturnsAsync((Cart?)null);
            _productServiceMock.Setup(p => p.GetProductById(1)).ReturnsAsync(menuItem);

            Func<Task> act = () => _cartService.AddItemToCart(email, dto);

            await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("Not enough stock");
        }
    }
}
