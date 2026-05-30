using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotificationMicroServiceApiNet.Application.DTOs;
using NotificationMicroServiceApiNet.Application.Interfaces;
using NotificationMicroServiceApiNet.Helpers;

namespace NotificationMicroServiceApiNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : BaseController
    {
        private readonly IEmailQueueService _emailQueueService;
        private readonly INotificationService _notificationService;

        public MessagesController(
            IEmailQueueService emailQueueService,
            INotificationService notificationService,
            ResponseHelper responseHelper)
            : base(responseHelper)
        {
            _emailQueueService = emailQueueService;
            _notificationService = notificationService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<IEnumerable<MessageDTO>>>> GetMessages()
        {
            var emails = await _emailQueueService.GetAll();
            var whatsapps = await _notificationService.GetAll();

            var messages = new List<MessageDTO>();
            messages.AddRange(emails.Select(e => new MessageDTO
            {
                Id = e.Id,
                Type = "email",
                ToEmail = e.ToEmail,
                Subject = e.Subject,
                Body = e.Body,
                Status = e.Status,
                RetryCount = e.RetryCount,
                ErrorMessage = e.ErrorMessage,
                CreatedAt = e.CreatedAt,
                SentAt = e.SentAt
            }));
            messages.AddRange(whatsapps.Select(w => new MessageDTO
            {
                Id = w.Id,
                Type = "whatsapp",
                PhoneNumber = w.PhoneNumber,
                OrderId = w.OrderId,
                Body = w.Message,
                Status = w.Status,
                RetryCount = w.RetryCount,
                ErrorMessage = w.ErrorMessage,
                CreatedAt = w.CreatedAt,
                SentAt = w.SentAt,
                ScheduledAt = w.ScheduledAt
            }));

            IEnumerable<MessageDTO> result = messages;
            return Ok(_responseHelper.CreateOkResponseService(result, "Messages retrieved successfully"));
        }

        [HttpGet("whatsapp")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<IEnumerable<MessageDTO>>>> GetWhatsAppMessages()
        {
            var whatsapps = await _notificationService.GetAll();
            var messages = whatsapps.Select(w => new MessageDTO
            {
                Id = w.Id,
                Type = "whatsapp",
                PhoneNumber = w.PhoneNumber,
                OrderId = w.OrderId,
                Body = w.Message,
                Status = w.Status,
                RetryCount = w.RetryCount,
                ErrorMessage = w.ErrorMessage,
                CreatedAt = w.CreatedAt,
                SentAt = w.SentAt,
                ScheduledAt = w.ScheduledAt
            });
            return Ok(_responseHelper.CreateOkResponseService<IEnumerable<MessageDTO>>(messages, "WhatsApp messages retrieved successfully"));
        }

        [HttpGet("emails")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<IEnumerable<MessageDTO>>>> GetEmailMessages()
        {
            var emails = await _emailQueueService.GetAll();
            var messages = emails.Select(e => new MessageDTO
            {
                Id = e.Id,
                Type = "email",
                ToEmail = e.ToEmail,
                Subject = e.Subject,
                Body = e.Body,
                Status = e.Status,
                RetryCount = e.RetryCount,
                ErrorMessage = e.ErrorMessage,
                CreatedAt = e.CreatedAt,
                SentAt = e.SentAt
            });
            return Ok(_responseHelper.CreateOkResponseService<IEnumerable<MessageDTO>>(messages, "Email messages retrieved successfully"));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> CreateMessage([FromBody] CreateMessageDTO dto)
        {
            if (dto.Type == "email")
            {
                if (string.IsNullOrEmpty(dto.ToEmail) || string.IsNullOrEmpty(dto.Subject) || string.IsNullOrEmpty(dto.Body))
                    return BadRequest(_responseHelper.CreateBadRequestResponseService<object>("ToEmail, Subject and Body are required for email messages"));

                await _emailQueueService.Enqueue(new CreateEmailQueueDTO
                {
                    ToEmail = dto.ToEmail,
                    Subject = dto.Subject,
                    Body = dto.Body,
                    ScheduledSendTime = dto.ScheduledAt
                });
                return Ok(_responseHelper.CreateOkResponseService<object>(null!, "Email queued successfully"));
            }
            else if (dto.Type == "whatsapp")
            {
                if (string.IsNullOrEmpty(dto.PhoneNumber))
                    return BadRequest(_responseHelper.CreateBadRequestResponseService<object>("PhoneNumber is required for WhatsApp messages"));

                await _notificationService.Schedule(new CreateNotificationDTO
                {
                    PhoneNumber = dto.PhoneNumber,
                    OrderId = dto.OrderId,
                    CustomerName = dto.CustomerName,
                    ScheduledAt = dto.ScheduledAt
                });
                return Ok(_responseHelper.CreateOkResponseService<object>(null!, "WhatsApp message scheduled successfully"));
            }

            return BadRequest(_responseHelper.CreateBadRequestResponseService<object>("Type must be 'email' or 'whatsapp'"));
        }
    }
}
