using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PaymentMicroServiceApiNet.Application.DTOs;
using PaymentMicroServiceApiNet.Application.Interfaces;

namespace PaymentMicroServiceApiNet.Application.Services
{
    public class StripeService : IStripeService
    {
        private readonly IStripeProvider _stripeProvider;
        private readonly IOrderService _orderService;
        private readonly StripeSettings _stripeSettings;
        private readonly ILogger<StripeService> _logger;

        public StripeService(
            IStripeProvider stripeProvider,
            IOrderService orderService,
            IOptions<StripeSettings> stripeOptions,
            ILogger<StripeService> logger)
        {
            _stripeProvider = stripeProvider;
            _orderService = orderService;
            _stripeSettings = stripeOptions.Value;
            _logger = logger;
        }

        public async Task<CheckoutSessionResponseDTO?> CreateCheckoutSession(CreateCheckoutSessionDTO dto)
        {
            var order = await _orderService.GetOrderById(dto.OrderId);
            if (order == null)
                throw new ArgumentException($"Order {dto.OrderId} not found");

            var (sessionId, sessionUrl, paymentIntentId) = await _stripeProvider.CreateCheckoutSessionAsync(
                (long)(order.TotalAmount * 100),
                dto.Currency,
                dto.OrderId.ToString(),
                _stripeSettings.SuccessUrl,
                _stripeSettings.CancelUrl
            );

            return new CheckoutSessionResponseDTO
            {
                SessionId = sessionId,
                SessionUrl = sessionUrl,
                PaymentIntentId = paymentIntentId
            };
        }

        public async Task<bool> ConfirmPayment(ConfirmPaymentDTO dto)
        {
            try
            {
                var (paymentStatus, metadata) = await _stripeProvider.GetPaymentSessionAsync(dto.SessionId);

                if (paymentStatus == "paid")
                {
                    var orderIdStr = metadata.GetValueOrDefault("order_id");
                    if (int.TryParse(orderIdStr, out int orderId))
                    {
                        _logger.LogInformation("Payment confirmed for Order {OrderId}. Session: {SessionId}", orderId, dto.SessionId);
                        await _orderService.UpdateOrderStatus(orderId, "Paid");
                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error confirming payment for session {SessionId}", dto.SessionId);
                return false;
            }
        }
    }
}
