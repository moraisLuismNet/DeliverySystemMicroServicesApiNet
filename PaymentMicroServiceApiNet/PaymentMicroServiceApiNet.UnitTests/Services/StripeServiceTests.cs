using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using PaymentMicroServiceApiNet.Application.DTOs;
using PaymentMicroServiceApiNet.Application.Interfaces;
using PaymentMicroServiceApiNet.Application.Services;

namespace PaymentMicroServiceApiNet.UnitTests.Services;

public class StripeServiceTests
{
    private readonly Mock<IStripeProvider> _stripeProviderMock;
    private readonly Mock<IOrderService> _orderServiceMock;
    private readonly IOptions<StripeSettings> _stripeSettings;
    private readonly Mock<ILogger<StripeService>> _loggerMock;
    private readonly StripeService _service;

    public StripeServiceTests()
    {
        _stripeProviderMock = new Mock<IStripeProvider>();
        _orderServiceMock = new Mock<IOrderService>();
        _stripeSettings = Options.Create(new StripeSettings
        {
            SecretKey = "sk_test_xxx",
            PublishableKey = "pk_test_xxx",
            SuccessUrl = "http://localhost:4200/payment/success",
            CancelUrl = "http://localhost:4200/payment/cancel"
        });
        _loggerMock = new Mock<ILogger<StripeService>>();

        _service = new StripeService(
            _stripeProviderMock.Object,
            _orderServiceMock.Object,
            _stripeSettings,
            _loggerMock.Object);
    }

    [Fact]
    public async Task CreateCheckoutSession_WithValidOrder_ReturnsSession()
    {
        var dto = new CreateCheckoutSessionDTO { OrderId = 1, Currency = "usd" };
        var order = new OrderDTO { Id = 1, TotalAmount = 99.99m };

        _orderServiceMock.Setup(x => x.GetOrderById(1)).ReturnsAsync(order);
        _stripeProviderMock
            .Setup(x => x.CreateCheckoutSessionAsync(
                9999, "usd", "1",
                "http://localhost:4200/payment/success",
                "http://localhost:4200/payment/cancel"))
            .ReturnsAsync(("cs_test_123", "https://checkout.stripe.com/pay/cs_test_123", "pi_test_123"));

        var result = await _service.CreateCheckoutSession(dto);

        result.Should().NotBeNull();
        result!.SessionId.Should().Be("cs_test_123");
        result.SessionUrl.Should().Be("https://checkout.stripe.com/pay/cs_test_123");
        result.PaymentIntentId.Should().Be("pi_test_123");
    }

    [Fact]
    public async Task CreateCheckoutSession_WithNonExistingOrder_ThrowsArgumentException()
    {
        var dto = new CreateCheckoutSessionDTO { OrderId = 999, Currency = "usd" };

        _orderServiceMock.Setup(x => x.GetOrderById(999)).ReturnsAsync((OrderDTO?)null);

        Func<Task> act = () => _service.CreateCheckoutSession(dto);

        await act.Should().ThrowAsync<ArgumentException>().WithMessage("Order 999 not found");
    }

    [Fact]
    public async Task ConfirmPayment_WithValidSession_ReturnsTrue()
    {
        var dto = new ConfirmPaymentDTO { SessionId = "cs_test_123" };
        var metadata = new Dictionary<string, string> { { "order_id", "1" } };

        _stripeProviderMock
            .Setup(x => x.GetPaymentSessionAsync("cs_test_123"))
            .ReturnsAsync(("paid", metadata));

        _orderServiceMock.Setup(x => x.UpdateOrderStatus(1, "Paid")).ReturnsAsync(true);

        var result = await _service.ConfirmPayment(dto);

        result.Should().BeTrue();
        _orderServiceMock.Verify(x => x.UpdateOrderStatus(1, "Paid"), Times.Once);
    }
}
