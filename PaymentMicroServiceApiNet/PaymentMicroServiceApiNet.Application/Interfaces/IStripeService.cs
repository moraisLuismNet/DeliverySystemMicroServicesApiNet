using PaymentMicroServiceApiNet.Application.DTOs;

namespace PaymentMicroServiceApiNet.Application.Interfaces
{
    public interface IStripeService
    {
        Task<CheckoutSessionResponseDTO?> CreateCheckoutSession(CreateCheckoutSessionDTO dto);
        Task<bool> ConfirmPayment(ConfirmPaymentDTO dto);
    }
}
