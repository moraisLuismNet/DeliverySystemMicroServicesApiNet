using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NotificationMicroServiceApiNet.Application.DTOs;
using NotificationMicroServiceApiNet.Application.Interfaces;
using NotificationMicroServiceApiNet.Controllers;
using NotificationMicroServiceApiNet.Helpers;

namespace NotificationMicroServiceApiNet.UnitTests.Controllers
{
    public class MessagesControllerTests
    {
        private readonly Mock<IEmailQueueService> _emailQueueServiceMock;
        private readonly Mock<INotificationService> _notificationServiceMock;
        private readonly ResponseHelper _responseHelper;
        private readonly MessagesController _controller;

        public MessagesControllerTests()
        {
            _emailQueueServiceMock = new Mock<IEmailQueueService>();
            _notificationServiceMock = new Mock<INotificationService>();
            _responseHelper = new ResponseHelper();
            _controller = new MessagesController(
                _emailQueueServiceMock.Object,
                _notificationServiceMock.Object,
                _responseHelper);
        }

        [Fact]
        public async Task GetMessages_ReturnsOkResult()
        {
            var emails = new List<EmailMessageDTO>
            {
                new() { Id = 1, ToEmail = "test@test.com", Subject = "Test", Body = "Body" }
            };
            var whatsapps = new List<WhatsAppMessageDTO>
            {
                new() { Id = 2, PhoneNumber = "+123456789", Message = "Test message" }
            };
            _emailQueueServiceMock.Setup(s => s.GetAll()).ReturnsAsync(emails);
            _notificationServiceMock.Setup(s => s.GetAll()).ReturnsAsync(whatsapps);

            var result = await _controller.GetMessages();

            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);

            var response = okResult.Value as ApiResponse<IEnumerable<MessageDTO>>;
            response.Should().NotBeNull();
            response!.Success.Should().BeTrue();
            response.Data.Should().HaveCount(2);
            response.Data!.Should().Contain(m => m.Type == "email" && m.ToEmail == "test@test.com");
            response.Data.Should().Contain(m => m.Type == "whatsapp" && m.PhoneNumber == "+123456789");
        }

        [Fact]
        public async Task CreateMessage_Email_ReturnsOkResult()
        {
            var dto = new CreateMessageDTO
            {
                Type = "email",
                ToEmail = "user@test.com",
                Subject = "Welcome",
                Body = "Hello!"
            };
            _emailQueueServiceMock.Setup(s => s.Enqueue(It.IsAny<CreateEmailQueueDTO>())).Returns(Task.CompletedTask);

            var result = await _controller.CreateMessage(dto);

            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);

            var response = okResult.Value as ApiResponse<object>;
            response.Should().NotBeNull();
            response!.Success.Should().BeTrue();
            response.Message.Should().Be("Email queued successfully");

            _emailQueueServiceMock.Verify(s => s.Enqueue(It.Is<CreateEmailQueueDTO>(e =>
                e.ToEmail == "user@test.com" && e.Subject == "Welcome" && e.Body == "Hello!")), Times.Once);
        }

        [Fact]
        public async Task CreateMessage_WhatsApp_ReturnsOkResult()
        {
            var dto = new CreateMessageDTO
            {
                Type = "whatsapp",
                PhoneNumber = "+123456789",
                OrderId = 42,
                CustomerName = "John"
            };
            _notificationServiceMock.Setup(s => s.Schedule(It.IsAny<CreateNotificationDTO>())).Returns(Task.CompletedTask);

            var result = await _controller.CreateMessage(dto);

            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(200);

            var response = okResult.Value as ApiResponse<object>;
            response.Should().NotBeNull();
            response!.Success.Should().BeTrue();
            response.Message.Should().Be("WhatsApp message scheduled successfully");

            _notificationServiceMock.Verify(s => s.Schedule(It.Is<CreateNotificationDTO>(n =>
                n.PhoneNumber == "+123456789" && n.OrderId == 42 && n.CustomerName == "John")), Times.Once);
        }

        [Fact]
        public async Task CreateMessage_InvalidType_ReturnsBadRequest()
        {
            var dto = new CreateMessageDTO
            {
                Type = "sms",
                PhoneNumber = "+123456789"
            };

            var result = await _controller.CreateMessage(dto);

            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(400);
        }
    }
}
