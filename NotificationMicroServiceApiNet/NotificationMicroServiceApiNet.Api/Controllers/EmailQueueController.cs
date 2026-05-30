using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotificationMicroServiceApiNet.Application.DTOs;
using NotificationMicroServiceApiNet.Application.Interfaces;
using NotificationMicroServiceApiNet.Helpers;

namespace NotificationMicroServiceApiNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmailQueueController : BaseController
    {
        private readonly IEmailQueueService _emailQueueService;

        public EmailQueueController(IEmailQueueService emailQueueService, ResponseHelper responseHelper)
            : base(responseHelper)
        {
            _emailQueueService = emailQueueService;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<object>>> Enqueue([FromBody] CreateEmailQueueDTO dto)
        {
            await _emailQueueService.Enqueue(dto);
            return Ok(_responseHelper.CreateOkResponseService<object>(null!, "Email queued successfully"));
        }
    }
}
