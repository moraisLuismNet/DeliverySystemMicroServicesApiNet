using CartMicroServiceApiNet.Application.DTOs;

namespace CartMicroServiceApiNet.Application.Interfaces
{
    public interface ICartService
    {
        Task<IEnumerable<CartDTO>?> GetAll();
        Task<CartDTO?> GetCartByEmail(string email);
        Task<CartDTO?> AddItemToCart(string userEmail, CartItemAddDTO dto);
        Task<CartDTO?> UpdateCartItem(string userEmail, CartItemUpdateDTO dto);
        Task<CartDTO?> RemoveCartItem(string userEmail, int cartItemId);
        Task ClearCart(string userEmail, bool restoreStock = true);
        Task<decimal> GetCartTotal(string userEmail);
        Task<CartDTO> GetOrCreateCart(string userEmail);
        Task<CheckoutResponseDTO?> CheckoutAsync(string userEmail, CheckoutRequestDTO request);
        Task RestoreCartAfterCancel(string userEmail);
    }
}
