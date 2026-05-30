using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PaymentMicroServiceApiNet.Application.DTOs;
using PaymentMicroServiceApiNet.Application.Interfaces;
using Stripe;
using Stripe.Checkout;

namespace PaymentMicroServiceApiNet.Infrastructure.Services
{
    public class StripeProvider : IStripeProvider
    {
        private readonly StripeSettings _stripeSettings;
        private readonly ILogger<StripeProvider> _logger;

        public StripeProvider(IOptions<StripeSettings> stripeOptions, ILogger<StripeProvider> logger)
        {
            _stripeSettings = stripeOptions.Value;
            _logger = logger;
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
        }

        public async Task<(string SessionId, string SessionUrl, string? PaymentIntentId)> CreateCheckoutSessionAsync(
            long amount, string currency, string orderId, string successUrl, string cancelUrl)
        {
            var options = new SessionCreateOptions
            {
                Locale = "en",
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = currency,
                            UnitAmount = amount,
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = $"Payment for Order #{orderId}"
                            }
                        },
                        Quantity = 1
                    }
                },
                Mode = "payment",
                SuccessUrl = successUrl + "?session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = $"{cancelUrl}?order_id={orderId}",
                Metadata = new Dictionary<string, string>
                {
                    { "order_id", orderId }
                }
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options);

            return (session.Id, session.Url, session.PaymentIntentId);
        }

        public async Task<(string PaymentStatus, Dictionary<string, string> Metadata)> GetPaymentSessionAsync(string sessionId)
        {
            var service = new SessionService();
            var session = await service.GetAsync(sessionId);
            return (session.PaymentStatus, session.Metadata);
        }
    }
}
