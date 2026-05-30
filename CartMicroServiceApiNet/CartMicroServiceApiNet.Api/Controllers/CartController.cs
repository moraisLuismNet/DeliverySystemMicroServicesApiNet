using CartMicroServiceApiNet.Application.DTOs;
using CartMicroServiceApiNet.Application.Interfaces;
using CartMicroServiceApiNet.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CartMicroServiceApiNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : BaseController
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService, ResponseHelper responseHelper)
            : base(responseHelper)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<CartDTO>>> GetCart()
        {
            var email = CurrentUserEmail;
            if (string.IsNullOrEmpty(email))
                return Unauthorized<CartDTO>("User not authenticated");
            return await ExecuteAsync(() => _cartService.GetCartByEmail(email), "Cart retrieved successfully");
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<IEnumerable<CartDTO>>>> GetAdmin()
        {
            var email = CurrentUserEmail;
            if (string.IsNullOrEmpty(email))
                return Unauthorized<IEnumerable<CartDTO>>("Admin not authenticated");
            return await ExecuteAsync(async () =>
            {
                var carts = await _cartService.GetAll();
                return (IEnumerable<CartDTO>?)carts?.Where(c => c.UserEmail != email && c.Enabled && c.Items.Any()).ToList();
            }, "All carts retrieved successfully");
        }

        [HttpPost("items")]
        public async Task<ActionResult<ApiResponse<CartDTO>>> AddItem([FromBody] CartItemAddDTO dto)
        {
            var email = CurrentUserEmail;
            if (string.IsNullOrEmpty(email))
                return Unauthorized<CartDTO>("User not authenticated");
            return await ExecuteAsync(() => _cartService.AddItemToCart(email, dto), "Item added to cart successfully");
        }

        [HttpPut("items")]
        public async Task<ActionResult<ApiResponse<CartDTO>>> UpdateItem([FromBody] CartItemUpdateDTO dto)
        {
            var email = CurrentUserEmail;
            if (string.IsNullOrEmpty(email))
                return Unauthorized<CartDTO>("User not authenticated");
            return await ExecuteAsync(() => _cartService.UpdateCartItem(email, dto), "Cart item updated successfully");
        }

        [HttpDelete("items/{cartItemId}")]
        public async Task<ActionResult<ApiResponse<CartDTO>>> RemoveItem(int cartItemId)
        {
            var email = CurrentUserEmail;
            if (string.IsNullOrEmpty(email))
                return Unauthorized<CartDTO>("User not authenticated");
            return await ExecuteAsync(() => _cartService.RemoveCartItem(email, cartItemId), "Item removed from cart successfully");
        }

        [HttpDelete]
        public async Task<ActionResult<ApiResponse<object>>> ClearCart([FromQuery] bool restoreStock = true)
        {
            var email = CurrentUserEmail;
            if (string.IsNullOrEmpty(email))
                return Unauthorized<object>("User not authenticated");
            await _cartService.ClearCart(email, restoreStock);
            return Ok(_responseHelper.CreateOkResponseService<object>(null!, "Cart cleared successfully"));
        }

        [HttpPost("restore")]
        public async Task<ActionResult<ApiResponse<object>>> RestoreCart()
        {
            var email = CurrentUserEmail;
            if (string.IsNullOrEmpty(email))
                return Unauthorized<object>("User not authenticated");
            await _cartService.RestoreCartAfterCancel(email);
            return Ok(_responseHelper.CreateOkResponseService<object>(null!, "Cart restored successfully"));
        }

        [HttpPost("checkout")]
        public async Task<ActionResult<ApiResponse<CheckoutResponseDTO>>> Checkout([FromBody] CheckoutRequestDTO dto)
        {
            var email = CurrentUserEmail;
            if (string.IsNullOrEmpty(email))
                return Unauthorized<CheckoutResponseDTO>("User not authenticated");
            return await ExecuteAsync(() => _cartService.CheckoutAsync(email, dto), "Checkout completed successfully");
        }
    }
}
