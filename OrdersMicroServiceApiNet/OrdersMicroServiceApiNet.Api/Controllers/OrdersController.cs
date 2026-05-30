using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrdersMicroServiceApiNet.Application.DTOs;
using OrdersMicroServiceApiNet.Application.Interfaces;
using OrdersMicroServiceApiNet.Helpers;

namespace OrdersMicroServiceApiNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : BaseController
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService, ResponseHelper responseHelper)
            : base(responseHelper)
        {
            _orderService = orderService;
        }

        [HttpGet("my")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<ApiResponse<IEnumerable<OrderDTO>>>> GetMyOrders()
        {
            var email = CurrentUserEmail;
            if (string.IsNullOrEmpty(email))
                return Unauthorized<IEnumerable<OrderDTO>>("User not authenticated");
            return await ExecuteAsync(() => _orderService.GetByUser(email), "Orders retrieved successfully");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<IEnumerable<OrderDTO>>>> GetAll()
        {
            return await ExecuteAsync(() => _orderService.GetAll(), "All orders retrieved successfully");
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<OrderDTO>>> GetById(int id)
        {
            return await ExecuteAsync(() => _orderService.GetById(id), "Order retrieved successfully");
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ApiResponse<OrderDTO>>> Create([FromBody] CreateOrderDTO dto)
        {
            var email = CurrentUserEmail;
            if (string.IsNullOrEmpty(email))
                return Unauthorized<OrderDTO>("User not authenticated");
            return await ExecuteAsync(() => _orderService.Create(email, dto), "Order created successfully");
        }

        [HttpPost("{id}/confirm")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<ApiResponse<OrderDTO>>> Confirm(int id)
        {
            return await ExecuteAsync(() => _orderService.Confirm(id), "Order confirmed successfully");
        }

        [HttpPut("{id}/status")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<OrderDTO>>> UpdateStatus(int id, [FromBody] string status)
        {
            return await ExecuteAsync(() => _orderService.UpdateStatus(id, status), "Status updated successfully");
        }

        [HttpPost("{id}/pay")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<ApiResponse<OrderDTO>>> Pay(int id)
        {
            return await ExecuteAsync(() => _orderService.Pay(id), "Payment processed successfully");
        }

        [HttpGet("payment/success")]
        public ActionResult<ApiResponse<object>> PaymentSuccess([FromQuery] int? orderId)
        {
            var message = orderId.HasValue
                ? $"Payment for order #{orderId} completed successfully"
                : "Payment completed successfully";
            return Ok(_responseHelper.CreateOkResponseService<object>(null!, message));
        }

        [HttpGet("payment/cancel")]
        public ActionResult<ApiResponse<object>> PaymentCancel([FromQuery] int? orderId)
        {
            var message = orderId.HasValue
                ? $"Payment for order #{orderId} was cancelled"
                : "Payment was cancelled";
            return Ok(_responseHelper.CreateOkResponseService<object>(null!, message));
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<OrderDTO>>> Cancel(int id)
        {
            return await ExecuteAsync(() => _orderService.Cancel(id), "Order cancelled successfully");
        }
    }
}
