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
    public class EmailQueueServiceTests
    {
        private readonly Mock<IEmailQueueRepository> _repositoryMock;
        private readonly Mock<IEmailProvider> _emailProviderMock;
        private readonly Mock<ILogger<EmailQueueService>> _loggerMock;
        private readonly EmailQueueService _service;

        public EmailQueueServiceTests()
        {
            _repositoryMock = new Mock<IEmailQueueRepository>();
            _emailProviderMock = new Mock<IEmailProvider>();
            _loggerMock = new Mock<ILogger<EmailQueueService>>();
            _service = new EmailQueueService(
                _repositoryMock.Object,
                _emailProviderMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsAllEmails()
        {
            var emails = new List<EmailQueue>
            {
                new()
                {
                    Id = 1,
                    ToEmail = "a@test.com",
                    Subject = "Subj1",
                    Body = "Body1",
                    Status = QueueStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = 2,
                    ToEmail = "b@test.com",
                    Subject = "Subj2",
                    Body = "Body2",
                    Status = QueueStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                }
            };
            _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(emails);

            var result = await _service.GetAll();

            result.Should().HaveCount(2);
            result.First().ToEmail.Should().Be("a@test.com");
        }

        [Fact]
        public async Task Enqueue_CreatesAndSaves()
        {
            var dto = new CreateEmailQueueDTO
            {
                ToEmail = "user@test.com",
                Subject = "Hello",
                Body = "World"
            };

            await _service.Enqueue(dto);

            _repositoryMock.Verify(r => r.AddAsync(It.Is<EmailQueue>(e =>
                e.ToEmail == dto.ToEmail &&
                e.Subject == dto.Subject &&
                e.Body == dto.Body &&
                e.Status == QueueStatus.Pending)), Times.Once);
            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task ProcessPending_ProcessesPendingEmails()
        {
            var pendingEmail = new EmailQueue
            {
                Id = 1,
                ToEmail = "user@test.com",
                Subject = "Test",
                Body = "Body",
                Status = QueueStatus.Pending,
                RetryCount = 0,
                CreatedAt = DateTime.UtcNow
            };
            _repositoryMock.Setup(r => r.GetPendingAsync(It.IsAny<int>()))
                .ReturnsAsync(new List<EmailQueue> { pendingEmail });
            _emailProviderMock.Setup(p => p.SendEmailAsync(
                pendingEmail.ToEmail, pendingEmail.Subject, pendingEmail.Body))
                .Returns(Task.CompletedTask);

            await _service.ProcessPending();

            pendingEmail.Status.Should().Be(QueueStatus.Sent);
            pendingEmail.SentAt.Should().NotBeNull();
            _emailProviderMock.Verify(p => p.SendEmailAsync(
                pendingEmail.ToEmail, pendingEmail.Subject, pendingEmail.Body), Times.Once);
            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task ProcessPending_MarksFailedAfterMaxRetries()
        {
            var failedEmail = new EmailQueue
            {
                Id = 1,
                ToEmail = "user@test.com",
                Subject = "Test",
                Body = "Body",
                Status = QueueStatus.Pending,
                RetryCount = 2,
                CreatedAt = DateTime.UtcNow
            };
            _repositoryMock.Setup(r => r.GetPendingAsync(It.IsAny<int>()))
                .ReturnsAsync(new List<EmailQueue> { failedEmail });
            _emailProviderMock.Setup(p => p.SendEmailAsync(
                failedEmail.ToEmail, failedEmail.Subject, failedEmail.Body))
                .ThrowsAsync(new InvalidOperationException("Provider error"));

            await _service.ProcessPending();

            failedEmail.Status.Should().Be(QueueStatus.Failed);
            failedEmail.RetryCount.Should().Be(3);
            failedEmail.ErrorMessage.Should().Contain("Provider error");
            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
    }
}
