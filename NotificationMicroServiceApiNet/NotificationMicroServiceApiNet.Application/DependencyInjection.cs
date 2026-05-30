using Microsoft.Extensions.DependencyInjection;
using NotificationMicroServiceApiNet.Application.Interfaces;
using NotificationMicroServiceApiNet.Application.Services;

namespace NotificationMicroServiceApiNet.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IEmailQueueService, EmailQueueService>();
            services.AddScoped<INotificationService, NotificationService>();

            return services;
        }
    }
}
