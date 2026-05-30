using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NotificationMicroServiceApiNet.Application.Interfaces;
using NotificationMicroServiceApiNet.Domain.Interfaces;
using NotificationMicroServiceApiNet.Infrastructure.Configuration;
using NotificationMicroServiceApiNet.Infrastructure.Data;
using NotificationMicroServiceApiNet.Infrastructure.Providers;
using NotificationMicroServiceApiNet.Infrastructure.Repositories;
using NotificationMicroServiceApiNet.Infrastructure.Services;

namespace NotificationMicroServiceApiNet.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var databaseSettings = configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>()
                ?? throw new InvalidOperationException("Database settings are not configured.");

            services.AddDbContext<NotificationContext>(options =>
            {
                switch (databaseSettings.Provider)
                {
                    case "SqlServer":
                        options.UseSqlServer(databaseSettings.ConnectionStrings.SqlServer);
                        break;
                    case "MySQL":
                        options.UseMySql(databaseSettings.ConnectionStrings.MySQL, ServerVersion.AutoDetect(databaseSettings.ConnectionStrings.MySQL));
                        break;
                    case "PostgreSQL":
                        options.UseNpgsql(databaseSettings.ConnectionStrings.PostgreSQL);
                        break;
                    case "SQLite":
                        options.UseSqlite(databaseSettings.ConnectionStrings.SQLite);
                        break;
                    default:
                        options.UseSqlServer(databaseSettings.ConnectionStrings.SqlServer);
                        break;
                }
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.TrackAll);
            });

            services.AddScoped<IEmailQueueRepository, EmailQueueRepository>();
            services.AddScoped<INotificationQueueRepository, NotificationQueueRepository>();

            services.AddHttpClient<IEmailProvider, BrevoEmailProvider>();
            services.AddHttpClient<IWhatsAppProvider, OpenWAWhatsAppProvider>();
            services.AddScoped<IOpenWASessionService, OpenWASessionService>();

            services.AddHostedService<EmailWorker>();
            services.AddHostedService<NotificationWorker>();

            services.Configure<EmailConfiguration>(configuration.GetSection("EmailConfiguration"));
            services.Configure<WhatsAppConfiguration>(configuration.GetSection("WhatsAppConfiguration"));

            return services;
        }

        public static async Task InitializeDatabaseAsync(this WebApplication app)
        {
            try
            {
                using var scope = app.Services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<NotificationContext>();
                await context.Database.EnsureCreatedAsync();
            }
            catch (Exception ex)
            {
                app.Logger.LogWarning(ex, "Database initialization skipped (expected in test environments)");
            }
        }
    }
}
