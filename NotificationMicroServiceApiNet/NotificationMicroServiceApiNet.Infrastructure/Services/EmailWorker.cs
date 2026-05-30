using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NotificationMicroServiceApiNet.Application.Interfaces;

namespace NotificationMicroServiceApiNet.Infrastructure.Services
{
    public class EmailWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<EmailWorker> _logger;
        private readonly TimeSpan _checkInterval = TimeSpan.FromSeconds(30);

        public EmailWorker(IServiceProvider serviceProvider, ILogger<EmailWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Email Worker is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var emailQueueService = scope.ServiceProvider.GetRequiredService<IEmailQueueService>();
                        await emailQueueService.ProcessPending();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while processing email queue.");
                }

                await Task.Delay(_checkInterval, stoppingToken);
            }

            _logger.LogInformation("Email Worker is stopping.");
        }
    }
}
