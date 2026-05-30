using Microsoft.Extensions.Logging;
using NotificationMicroServiceApiNet.Application.DTOs;
using NotificationMicroServiceApiNet.Application.Interfaces;
using NotificationMicroServiceApiNet.Application.Mappings;
using NotificationMicroServiceApiNet.Domain.Entities;
using NotificationMicroServiceApiNet.Domain.Enums;
using NotificationMicroServiceApiNet.Domain.Interfaces;

namespace NotificationMicroServiceApiNet.Application.Services
{
    public class EmailQueueService : IEmailQueueService
    {
        private readonly IEmailQueueRepository _repository;
        private readonly IEmailProvider _emailProvider;
        private readonly ILogger<EmailQueueService> _logger;

        public EmailQueueService(
            IEmailQueueRepository repository,
            IEmailProvider emailProvider,
            ILogger<EmailQueueService> logger)
        {
            _repository = repository;
            _emailProvider = emailProvider;
            _logger = logger;
        }

        public async Task<IEnumerable<EmailMessageDTO>> GetAll()
        {
            var emails = await _repository.GetAllAsync();
            return emails.Select(e => e.ToDTO());
        }

        public async Task<IEnumerable<EmailMessageDTO>> GetPending()
        {
            var emails = await _repository.GetPendingAsync(100);
            return emails.Select(e => e.ToDTO());
        }

        public async Task Enqueue(CreateEmailQueueDTO dto)
        {
            var emailQueue = new EmailQueue
            {
                ToEmail = dto.ToEmail,
                Subject = dto.Subject,
                Body = dto.Body,
                Status = QueueStatus.Pending,
                ScheduledSendTime = dto.ScheduledSendTime ?? DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                ErrorMessage = string.Empty
            };

            await _repository.AddAsync(emailQueue);
            await _repository.SaveChangesAsync();
            _logger.LogInformation("Email queued for {ToEmail} with Subject {Subject}", dto.ToEmail, dto.Subject);
        }

        public async Task ProcessPending()
        {
            var pendingEmails = await _repository.GetPendingAsync();

            foreach (var email in pendingEmails)
            {
                try
                {
                    await _emailProvider.SendEmailAsync(email.ToEmail, email.Subject, email.Body);
                    email.Status = QueueStatus.Sent;
                    email.SentAt = DateTime.UtcNow;
                    email.ErrorMessage = string.Empty;
                    _logger.LogInformation("Email sent to {ToEmail}", email.ToEmail);
                }
                catch (Exception ex)
                {
                    email.RetryCount++;
                    email.ErrorMessage = $"Failed at {DateTime.UtcNow}: {ex.Message}";
                    if (email.RetryCount >= 3)
                    {
                        email.Status = QueueStatus.Failed;
                    }
                    _logger.LogError(ex, "Error sending email to {ToEmail}", email.ToEmail);
                }
            }

            await _repository.SaveChangesAsync();
        }
    }
}
