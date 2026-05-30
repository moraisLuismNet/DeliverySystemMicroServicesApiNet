using FluentAssertions;
using Moq;
using OrdersMicroServiceApiNet.Application.DTOs;
using OrdersMicroServiceApiNet.Application.Interfaces;
using OrdersMicroServiceApiNet.Application.Services;
using OrdersMicroServiceApiNet.Domain.Entities;
using OrdersMicroServiceApiNet.Domain.Interfaces;

namespace OrdersMicroServiceApiNet.UnitTests.Services;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _mockOrderRepository;
    private readonly Mock<IOrderItemRepository> _mockOrderItemRepository;
    private readonly Mock<IUserService> _mockUserService;
    private readonly Mock<IEmailService> _mockEmailService;
    private readonly OrderService _orderService;

    public OrderServiceTests()
    {
        _mockOrderRepository = new Mock<IOrderRepository>();
        _mockOrderItemRepository = new Mock<IOrderItemRepository>();
        _mockUserService = new Mock<IUserService>();
        _mockEmailService = new Mock<IEmailService>();
        _orderService = new OrderService(
            _mockOrderRepository.Object,
            _mockOrderItemRepository.Object,
            _mockUserService.Object,
            _mockEmailService.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsAllOrders()
    {
        var orders = new List<Order>
        {
            new Order { Id = 1, UserId = "user1@test.com", Status = "Pending", CreatedAt = DateTime.UtcNow },
            new Order { Id = 2, UserId = "user2@test.com", Status = "Confirmed", CreatedAt = DateTime.UtcNow }
        };

        _mockOrderRepository.Setup(r => r.GetAll()).ReturnsAsync(orders);
        _mockUserService.Setup(s => s.GetUserByEmail(It.IsAny<string>()))
            .ReturnsAsync(new UserDTO { Email = "user1@test.com", Name = "Test User" });

        var result = await _orderService.GetAll();

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        _mockOrderRepository.Verify(r => r.GetAll(), Times.Once);
    }

    [Fact]
    public async Task GetByUser_ReturnsUserOrders()
    {
        var userEmail = "user1@test.com";
        var user = new UserDTO { Email = userEmail, Name = "Test User" };
        var orders = new List<Order>
        {
            new Order { Id = 1, UserId = userEmail, Status = "Pending", CreatedAt = DateTime.UtcNow }
        };

        _mockUserService.Setup(s => s.GetUserByEmail(userEmail)).ReturnsAsync(user);
        _mockOrderRepository.Setup(r => r.GetByUserId(userEmail)).ReturnsAsync(orders);

        var result = await _orderService.GetByUser(userEmail);

        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        _mockUserService.Verify(s => s.GetUserByEmail(userEmail), Times.AtLeastOnce);
        _mockOrderRepository.Verify(r => r.GetByUserId(userEmail), Times.Once);
    }

    [Fact]
    public async Task GetByUser_UserNotFound_ReturnsNull()
    {
        var userEmail = "nonexistent@test.com";
        _mockUserService.Setup(s => s.GetUserByEmail(userEmail)).ReturnsAsync((UserDTO?)null);

        var result = await _orderService.GetByUser(userEmail);

        result.Should().BeNull();
        _mockOrderRepository.Verify(r => r.GetByUserId(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task GetById_WithExistingId_ReturnsOrder()
    {
        var orderId = 1;
        var order = new Order { Id = orderId, UserId = "user1@test.com", Status = "Pending" };

        _mockOrderRepository.Setup(r => r.GetById(orderId)).ReturnsAsync(order);
        _mockUserService.Setup(s => s.GetUserByEmail(It.IsAny<string>()))
            .ReturnsAsync(new UserDTO { Email = "user1@test.com", Name = "Test" });

        var result = await _orderService.GetById(orderId);

        result.Should().NotBeNull();
        result!.Id.Should().Be(orderId);
        _mockOrderRepository.Verify(r => r.GetById(orderId), Times.Once);
    }

    [Fact]
    public async Task GetById_WithNonExistingId_ReturnsNull()
    {
        var orderId = 999;
        _mockOrderRepository.Setup(r => r.GetById(orderId)).ReturnsAsync((Order?)null);

        var result = await _orderService.GetById(orderId);

        result.Should().BeNull();
    }

    [Fact]
    public async Task Create_WithValidData_CreatesAndReturnsOrder()
    {
        var userEmail = "user1@test.com";
        var user = new UserDTO { Email = userEmail, Name = "Test User" };
        var createDto = new CreateOrderDTO
        {
            RestaurantId = 1,
            DeliveryAddress = "123 Test St",
            Reference = "REF001",
            Origin = "Web"
        };

        _mockUserService.Setup(s => s.GetUserByEmail(userEmail)).ReturnsAsync(user);
        _mockOrderRepository.Setup(r => r.Add(It.IsAny<Order>())).Returns(Task.CompletedTask);
        _mockOrderRepository.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var result = await _orderService.Create(userEmail, createDto);

        result.Should().NotBeNull();
        result!.UserId.Should().Be(userEmail);
        result.RestaurantId.Should().Be(createDto.RestaurantId);
        result.Status.Should().Be("Pending");
        _mockOrderRepository.Verify(r => r.Add(It.IsAny<Order>()), Times.Once);
        _mockOrderRepository.Verify(r => r.Save(), Times.Once);
    }

    [Fact]
    public async Task Create_UserNotFound_ThrowsArgumentException()
    {
        var userEmail = "nonexistent@test.com";
        var createDto = new CreateOrderDTO { RestaurantId = 1, DeliveryAddress = "Test" };

        _mockUserService.Setup(s => s.GetUserByEmail(userEmail)).ReturnsAsync((UserDTO?)null);

        var act = async () => await _orderService.Create(userEmail, createDto);

        await act.Should().ThrowAsync<ArgumentException>().WithMessage("User not found");
    }

    [Fact]
    public async Task Cancel_WithValidPendingOrder_CancelsOrder()
    {
        var orderId = 1;
        var order = new Order { Id = orderId, UserId = "user1@test.com", Status = "Pending" };

        _mockOrderRepository.Setup(r => r.GetById(orderId)).ReturnsAsync(order);
        _mockUserService.Setup(s => s.GetUserByEmail(It.IsAny<string>()))
            .ReturnsAsync(new UserDTO { Email = "user1@test.com", Name = "Test" });

        var result = await _orderService.Cancel(orderId);

        result.Should().NotBeNull();
        result!.Status.Should().Be("Cancelled");
        _mockOrderRepository.Verify(r => r.Update(order), Times.Once);
        _mockOrderRepository.Verify(r => r.Save(), Times.Once);
    }

    [Fact]
    public async Task Cancel_WithCancelledOrder_ThrowsInvalidOperationException()
    {
        var orderId = 1;
        var order = new Order { Id = orderId, UserId = "user1@test.com", Status = "Cancelled" };

        _mockOrderRepository.Setup(r => r.GetById(orderId)).ReturnsAsync(order);

        var act = async () => await _orderService.Cancel(orderId);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Order cannot be cancelled because current status is 'Cancelled'");
    }

    [Fact]
    public async Task Cancel_WithNonExistingOrder_ReturnsNull()
    {
        var orderId = 999;
        _mockOrderRepository.Setup(r => r.GetById(orderId)).ReturnsAsync((Order?)null);

        var result = await _orderService.Cancel(orderId);

        result.Should().BeNull();
    }

    [Fact]
    public async Task Confirm_WithValidPendingOrder_ConfirmsOrder()
    {
        var orderId = 1;
        var order = new Order { Id = orderId, UserId = "user1@test.com", Status = "Pending" };

        _mockOrderRepository.Setup(r => r.GetById(orderId)).ReturnsAsync(order);
        _mockUserService.Setup(s => s.GetUserByEmail(It.IsAny<string>()))
            .ReturnsAsync(new UserDTO { Email = "user1@test.com", Name = "Test" });
        _mockEmailService.Setup(s => s.SendEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>()))
            .Returns(Task.CompletedTask);

        var result = await _orderService.Confirm(orderId);

        result.Should().NotBeNull();
        result!.Status.Should().Be("Confirmed");
        result.ConfirmedAt.Should().NotBeNull();
        _mockOrderRepository.Verify(r => r.Update(order), Times.Once);
        _mockOrderRepository.Verify(r => r.Save(), Times.Once);
        _mockEmailService.Verify(s => s.SendEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>()), Times.Once);
    }

    [Fact]
    public async Task Confirm_WithNonPendingOrder_ThrowsInvalidOperationException()
    {
        var orderId = 1;
        var order = new Order { Id = orderId, UserId = "user1@test.com", Status = "Confirmed" };

        _mockOrderRepository.Setup(r => r.GetById(orderId)).ReturnsAsync(order);

        var act = async () => await _orderService.Confirm(orderId);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Order cannot be confirmed because current status is 'Confirmed'");
    }
}
