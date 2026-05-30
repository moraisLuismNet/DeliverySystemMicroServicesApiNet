using CartMicroServiceApiNet.Application.DTOs;

namespace CartMicroServiceApiNet.Application.Interfaces
{
    public interface IProductService
    {
        Task<MenuItemDTO?> GetProductById(int id);
        Task EnrichCartDTO(CartDTO cartDTO);
        Task EnrichCartItemDTO(CartItemDTO itemDto);
        Task<bool> AdjustStock(int menuItemId, int delta);
    }
}
