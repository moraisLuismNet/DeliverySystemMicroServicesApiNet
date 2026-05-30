namespace CartMicroServiceApiNet.Application.Interfaces
{
    public interface IHttpPaymentService
    {
        Task<string?> CreateCheckoutSession(int orderId);
    }
}
