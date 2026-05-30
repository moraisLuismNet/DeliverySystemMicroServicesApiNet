using CartMicroServiceApiNet.Application.DTOs;
using CartMicroServiceApiNet.Application.Interfaces;
using CartMicroServiceApiNet.Application.Mappings;
using CartMicroServiceApiNet.Domain.Entities;
using CartMicroServiceApiNet.Domain.Interfaces;

namespace CartMicroServiceApiNet.Application.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IProductService _productService;
        private readonly IHttpOrderService _httpOrderService;
        private readonly IHttpPaymentService _httpPaymentService;
        private readonly IAlertService _alertService;

        public CartService(
            ICartRepository cartRepository,
            ICartItemRepository cartItemRepository,
            IProductService productService,
            IHttpOrderService httpOrderService,
            IHttpPaymentService httpPaymentService,
            IAlertService alertService)
        {
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _productService = productService;
            _httpOrderService = httpOrderService;
            _httpPaymentService = httpPaymentService;
            _alertService = alertService;
        }

        public async Task<IEnumerable<CartDTO>?> GetAll()
        {
            var carts = await _cartRepository.GetAll();
            var dtos = carts.Select(c => c.ToDTO()).ToList();
            foreach (var dto in dtos) await _productService.EnrichCartDTO(dto);
            return dtos;
        }

        public async Task<CartDTO?> GetCartByEmail(string email)
        {
            var cart = await _cartRepository.GetCartByUserEmail(email, true);
            if (cart == null) return new CartDTO { UserEmail = email, Items = new List<CartItemDTO>() };

            var dto = cart.ToDTO();
            await _productService.EnrichCartDTO(dto);
            return dto;
        }

        public async Task<CartDTO?> AddItemToCart(string userEmail, CartItemAddDTO dto)
        {
            var cart = await _cartRepository.GetCartByUserEmail(userEmail);
            if (cart == null)
            {
                cart = new Cart { UserEmail = userEmail, TotalPrice = 0, Enabled = true };
                await _cartRepository.Add(cart);
                await _cartRepository.Save();
            }

            var menuItem = await _productService.GetProductById(dto.MenuItemId);
            if (menuItem == null) throw new ArgumentException("Menu item not found");
            if (menuItem.Stock < dto.Quantity) throw new InvalidOperationException("Not enough stock");

            var existing = await _cartItemRepository.GetByCartAndMenuItem(cart.Id, dto.MenuItemId);
            if (existing == null)
            {
                existing = new CartItem
                {
                    CartId = cart.Id,
                    MenuItemId = dto.MenuItemId,
                    Quantity = dto.Quantity,
                    UnitPrice = menuItem.Price,
                    MenuItemName = menuItem.Name,
                    ImageUrl = menuItem.ImageUrl,
                    Stock = menuItem.Stock
                };
                await _cartItemRepository.Add(existing);
            }
            else
            {
                existing.Quantity += dto.Quantity;
                _cartItemRepository.Update(existing);
            }

            await _productService.AdjustStock(dto.MenuItemId, -dto.Quantity);
            int newStock = menuItem.Stock - dto.Quantity;
            if (newStock < 5)
                await _alertService.SendLowStockAlertAsync(menuItem.Id, menuItem.Name, newStock);

            cart.TotalPrice += (menuItem.Price * dto.Quantity);
            cart.UpdatedAt = DateTime.UtcNow;
            await _cartRepository.Save();

            var resultDto = cart.ToDTO();
            await _productService.EnrichCartDTO(resultDto);
            return resultDto;
        }

        public async Task<CartDTO?> UpdateCartItem(string userEmail, CartItemUpdateDTO dto)
        {
            var cart = await _cartRepository.GetCartByUserEmail(userEmail);
            if (cart == null) throw new ArgumentException("Cart not found");

            var item = await _cartItemRepository.GetByCartAndMenuItem(cart.Id, dto.MenuItemId);
            if (item == null) throw new ArgumentException("Item not found in cart");

            int oldQty = item.Quantity;
            int delta = oldQty - dto.Quantity;
            item.Quantity = dto.Quantity;

            if (delta != 0)
                await _productService.AdjustStock(dto.MenuItemId, delta);

            if (delta < 0)
            {
                var updatedItem = await _productService.GetProductById(dto.MenuItemId);
                if (updatedItem != null && updatedItem.Stock < 5)
                    await _alertService.SendLowStockAlertAsync(updatedItem.Id, updatedItem.Name, updatedItem.Stock);
            }

            decimal oldTotal = item.UnitPrice * oldQty;
            decimal newTotal = item.UnitPrice * item.Quantity;
            cart.TotalPrice = cart.TotalPrice - oldTotal + newTotal;
            cart.UpdatedAt = DateTime.UtcNow;

            _cartItemRepository.Update(item);
            await _cartRepository.Save();

            var resultDto = cart.ToDTO();
            await _productService.EnrichCartDTO(resultDto);
            return resultDto;
        }

        public async Task<CartDTO?> RemoveCartItem(string userEmail, int cartItemId)
        {
            var cart = await _cartRepository.GetCartByUserEmail(userEmail);
            if (cart == null) throw new ArgumentException("Cart not found");

            var item = await _cartItemRepository.GetById(cartItemId);
            if (item == null || item.CartId != cart.Id) throw new ArgumentException("Item not found in cart");

            cart.TotalPrice -= (item.UnitPrice * item.Quantity);
            cart.UpdatedAt = DateTime.UtcNow;

            await _productService.AdjustStock(item.MenuItemId, item.Quantity);
            _cartItemRepository.Delete(item);
            await _cartRepository.Save();

            var resultDto = cart.ToDTO();
            await _productService.EnrichCartDTO(resultDto);
            return resultDto;
        }

        public async Task ClearCart(string userEmail, bool restoreStock = true)
        {
            var cart = await _cartRepository.GetCartByUserEmail(userEmail);
            if (cart != null && cart.Items.Any() && restoreStock)
            {
                foreach (var item in cart.Items)
                {
                    await _productService.AdjustStock(item.MenuItemId, item.Quantity);
                }
            }
            await _cartRepository.ClearCart(userEmail);
        }

        public async Task<decimal> GetCartTotal(string userEmail)
        {
            var cart = await _cartRepository.GetCartByUserEmail(userEmail);
            return cart?.TotalPrice ?? 0;
        }

        public async Task<CartDTO> GetOrCreateCart(string userEmail)
        {
            var cart = await _cartRepository.GetCartByUserEmail(userEmail, false);
            if (cart == null)
            {
                cart = new Cart
                {
                    UserEmail = userEmail,
                    TotalPrice = 0,
                    Enabled = true
                };
                await _cartRepository.Add(cart);
                await _cartRepository.Save();
            }
            return cart.ToDTO();
        }

        public async Task RestoreCartAfterCancel(string userEmail)
        {
            var cart = await _cartRepository.GetCartByUserEmail(userEmail, false);
            if (cart == null) return;

            cart.Enabled = true;
            cart.UpdatedAt = DateTime.UtcNow;
            _cartRepository.Update(cart);
            await _cartRepository.Save();
        }

        public async Task<CheckoutResponseDTO?> CheckoutAsync(string userEmail, CheckoutRequestDTO request)
        {
            var cart = await _cartRepository.GetCartByUserEmail(userEmail);
            if (cart == null) throw new ArgumentException("Cart not found");
            if (!cart.Items.Any()) throw new InvalidOperationException("Cart is empty");

            var dto = cart.ToDTO();
            await _productService.EnrichCartDTO(dto);

            if (request.RestaurantId == 0 && dto.Items.Count > 0)
            {
                request.RestaurantId = dto.Items[0].RestaurantId;
            }

            foreach (var item in cart.Items)
            {
                var product = await _productService.GetProductById(item.MenuItemId);
                if (product == null) throw new ArgumentException($"Menu item {item.MenuItemId} not found");
                if (product.Stock < item.Quantity) throw new InvalidOperationException($"Not enough stock for {product.Name}");

                int reducedStock = item.Stock - item.Quantity;
                if (product.Stock > reducedStock)
                {
                    await _productService.AdjustStock(item.MenuItemId, -item.Quantity);

                    int newStock = product.Stock - item.Quantity;
                    if (newStock < 5)
                        await _alertService.SendLowStockAlertAsync(product.Id, product.Name, newStock);
                }
            }

            var orderId = await _httpOrderService.CreateOrder(userEmail, request, dto.Items);
            if (orderId == null) throw new InvalidOperationException("Failed to create order");

            var sessionUrl = await _httpPaymentService.CreateCheckoutSession(orderId.Value);
            if (string.IsNullOrEmpty(sessionUrl)) throw new InvalidOperationException("Failed to create payment session");

            cart.Enabled = false;
            cart.UpdatedAt = DateTime.UtcNow;
            await _cartRepository.Save();

            return new CheckoutResponseDTO
            {
                OrderId = orderId.Value,
                Url = sessionUrl
            };
        }
    }
}
