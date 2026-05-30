using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using NotificationMicroServiceApiNet.Application.DTOs;
using NotificationMicroServiceApiNet.Application.Services;
using NotificationMicroServiceApiNet.Domain.Entities;
using NotificationMicroServiceApiNet.Domain.Enums;
using NotificationMicroServiceApiNet.Domain.Interfaces;

namespace NotificationMicroServiceApiNet.UnitTests.Services
{
    public class NotificationServiceTests
    {
        private readonly Mock<INotificationQueueRepository> _repositoryMock;
        private readonly Mock<IWhatsAppProvider> _whatsAppProviderMock;
        private readonly Mock<ILogger<NotificationService>> _loggerMock;
        private readonly NotificationService _service;

        public NotificationServiceTests()
        {
            _repositoryMock = new Mock<INotificationQueueRepository>();
            _whatsAppProviderMock = new Mock<IWhatsAppProvider>();
            _loggerMock = new Mock<ILogger<NotificationService>>();
            _service = new NotificationService(
                _repositoryMock.Object,
                _whatsAppProviderMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsAllNotifications()
        {
            var notifications = new List<NotificationQueue>
            {
                new()
                {
                    Id = 1,
                    PhoneNumber = "+111111111",
                    Message = "Msg1",
                    OrderId = 1,
                    Status = QueueStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = 2,
                    PhoneNumber = "+222222222",
                    Message = "Msg2",
                    OrderId = 2,
                    Status = QueueStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                }
            };
            _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(notifications);

            var result = await _service.GetAll();

            result.Should().HaveCount(2);
            result.First().PhoneNumber.Should().Be("+111111111");
        }

        [Fact]
        public async Task Schedule_CreatesAndSaves()
        {
            var dto = new CreateNotificationDTO
            {
                PhoneNumber = "+123456789",
                OrderId = 42,
                CustomerName = "John"
            };

            await _service.Schedule(dto);

            _repositoryMock.Verify(r => r.AddAsync(It.Is<NotificationQueue>(n =>
                n.PhoneNumber == dto.PhoneNumber &&
                n.OrderId == dto.OrderId &&
                n.Message.Contains("John") &&
                n.Status == QueueStatus.Pending)), Times.Once);
            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task ProcessPending_ProcessesPendingNotifications()
        {
            var pending = new NotificationQueue
            {
                Id = 1,
                PhoneNumber = "+123456789",
                Message = "Test notification",
                Status = QueueStatus.Pending,
                RetryCount = 0,
                CreatedAt = DateTime.UtcNow
            };
            _repositoryMock.Setup(r => r.GetScheduledReadyAsync(It.IsAny<int>()))
                .ReturnsAsync(new List<NotificationQueue> { pending });
            _whatsAppProviderMock.Setup(p => p.SendTextAsync(
                pending.PhoneNumber, pending.Message))
                .Returns(Task.CompletedTask);

            await _service.ProcessPending();

            pending.Status.Should().Be(QueueStatus.Sent);
            pending.SentAt.Should().NotBeNull();
            _whatsAppProviderMock.Verify(p => p.SendTextAsync(
                pending.PhoneNumber, pending.Message), Times.Once);
            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task ProcessPending_MarksFailedAfterMaxRetries()
        {
            var failed = new NotificationQueue
            {
                Id = 1,
                PhoneNumber = "+123456789",
                Message = "Test",
                Status = QueueStatus.Pending,
                RetryCount = 2,
                CreatedAt = DateTime.UtcNow
            };
            _repositoryMock.Setup(r => r.GetScheduledReadyAsync(It.IsAny<int>()))
                .ReturnsAsync(new List<NotificationQueue> { failed });
            _whatsAppProviderMock.Setup(p => p.SendTextAsync(
                failed.PhoneNumber, failed.Message))
                .ThrowsAsync(new InvalidOperationException("Provider error"));

            await _service.ProcessPending();

            failed.Status.Should().Be(QueueStatus.Failed);
            failed.RetryCount.Should().Be(3);
            failed.ErrorMessage.Should().Contain("Provider error");
            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
    }
}
