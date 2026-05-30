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
    public class NotificationQueueController : BaseController
    {
        private readonly INotificationService _notificationService;

        public NotificationQueueController(INotificationService notificationService, ResponseHelper responseHelper)
            : base(responseHelper)
        {
            _notificationService = notificationService;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<object>>> Schedule([FromBody] CreateNotificationDTO dto)
        {
            await _notificationService.Schedule(dto);
            return Ok(_responseHelper.CreateOkResponseService<object>(null!, "WhatsApp notification scheduled successfully"));
        }
    }
}
