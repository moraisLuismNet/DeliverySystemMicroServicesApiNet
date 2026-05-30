using CartMicroServiceApiNet.Application.DTOs;

namespace CartMicroServiceApiNet.Application.Interfaces
{
    public interface IHttpOrderService
    {
        Task<int?> CreateOrder(string userEmail, CheckoutRequestDTO checkoutInfo, List<CartItemDTO> items);
    }
}
