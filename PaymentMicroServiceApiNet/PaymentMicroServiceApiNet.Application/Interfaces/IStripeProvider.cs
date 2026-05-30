namespace PaymentMicroServiceApiNet.Application.Interfaces
{
    public interface IStripeProvider
    {
        Task<(string SessionId, string SessionUrl, string? PaymentIntentId)> CreateCheckoutSessionAsync(
            long amount, string currency, string orderId, string successUrl, string cancelUrl);

        Task<(string PaymentStatus, Dictionary<string, string> Metadata)> GetPaymentSessionAsync(string sessionId);
    }
}
