using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentMicroServiceApiNet.Application.DTOs;
using PaymentMicroServiceApiNet.Application.Interfaces;
using PaymentMicroServiceApiNet.Helpers;

namespace PaymentMicroServiceApiNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : BaseController
    {
        private readonly IStripeService _stripeService;

        public PaymentController(IStripeService stripeService, ResponseHelper responseHelper)
            : base(responseHelper)
        {
            _stripeService = stripeService;
        }

        [HttpPost("create-checkout-session")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<CheckoutSessionResponseDTO>>> CreateCheckoutSession([FromBody] CreateCheckoutSessionDTO dto)
        {
            return await ExecuteAsync(() => _stripeService.CreateCheckoutSession(dto), "Checkout session created successfully");
        }

        [HttpPost("confirm-payment")]
        public async Task<ActionResult<ApiResponse<bool>>> ConfirmPayment([FromBody] ConfirmPaymentDTO dto)
        {
            return await ExecuteValueAsync(() => _stripeService.ConfirmPayment(dto), "Payment confirmed successfully");
        }

        [HttpGet("success")]
        public ActionResult<ApiResponse<object>> PaymentSuccess([FromQuery] string session_id)
        {
            return Ok(_responseHelper.CreateOkResponseService<object>(new { sessionId = session_id }, "Payment success"));
        }

        [HttpGet("cancel")]
        public ActionResult<ApiResponse<object>> PaymentCancel()
        {
            return Ok(_responseHelper.CreateOkResponseService<object>(null!, "Payment cancelled"));
        }
    }
}
