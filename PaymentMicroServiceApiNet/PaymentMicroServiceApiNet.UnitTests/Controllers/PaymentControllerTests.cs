using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using PaymentMicroServiceApiNet.Application.DTOs;
using PaymentMicroServiceApiNet.Application.Interfaces;
using PaymentMicroServiceApiNet.Controllers;
using PaymentMicroServiceApiNet.Helpers;

namespace PaymentMicroServiceApiNet.UnitTests.Controllers;

public class PaymentControllerTests
{
    private readonly Mock<IStripeService> _stripeServiceMock;
    private readonly ResponseHelper _responseHelper;
    private readonly PaymentController _controller;

    public PaymentControllerTests()
    {
        _stripeServiceMock = new Mock<IStripeService>();
        _responseHelper = new ResponseHelper();
        _controller = new PaymentController(_stripeServiceMock.Object, _responseHelper);
    }

    [Fact]
    public async Task CreateCheckoutSession_ReturnsOkResult()
    {
        var dto = new CreateCheckoutSessionDTO { OrderId = 1, Currency = "usd" };
        var response = new CheckoutSessionResponseDTO
        {
            SessionId = "cs_test_123",
            SessionUrl = "https://checkout.stripe.com/pay/cs_test_123",
            PaymentIntentId = "pi_test_123"
        };

        _stripeServiceMock.Setup(x => x.CreateCheckoutSession(dto)).ReturnsAsync(response);

        var result = await _controller.CreateCheckoutSession(dto);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);

        var apiResponse = okResult.Value as ApiResponse<CheckoutSessionResponseDTO>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().NotBeNull();
        apiResponse.Data!.SessionId.Should().Be("cs_test_123");
        apiResponse.Data.SessionUrl.Should().Be("https://checkout.stripe.com/pay/cs_test_123");
        apiResponse.Data.PaymentIntentId.Should().Be("pi_test_123");
    }

    [Fact]
    public async Task ConfirmPayment_ReturnsOkResult()
    {
        var dto = new ConfirmPaymentDTO { SessionId = "cs_test_123" };

        _stripeServiceMock.Setup(x => x.ConfirmPayment(dto)).ReturnsAsync(true);

        var result = await _controller.ConfirmPayment(dto);

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);

        var apiResponse = okResult.Value as ApiResponse<bool>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().BeTrue();
    }

    [Fact]
    public void PaymentSuccess_ReturnsOkResult()
    {
        var result = _controller.PaymentSuccess("cs_test_123");

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);

        var apiResponse = okResult.Value as ApiResponse<object>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
    }

    [Fact]
    public void PaymentCancel_ReturnsOkResult()
    {
        var result = _controller.PaymentCancel();

        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);

        var apiResponse = okResult.Value as ApiResponse<object>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
    }
}
