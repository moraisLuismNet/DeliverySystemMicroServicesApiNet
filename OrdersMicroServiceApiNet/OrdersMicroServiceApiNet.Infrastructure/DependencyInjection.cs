using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OrdersMicroServiceApiNet.Application.Interfaces;
using OrdersMicroServiceApiNet.Domain.Interfaces;
using OrdersMicroServiceApiNet.Infrastructure.Data;
using OrdersMicroServiceApiNet.Infrastructure.Models;
using OrdersMicroServiceApiNet.Infrastructure.Repositories;
using OrdersMicroServiceApiNet.Infrastructure.Services;

namespace OrdersMicroServiceApiNet.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var databaseSettings = configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>() ?? throw new InvalidOperationException("Database settings are not configured.");

            services.AddDbContext<OrdersContext>(options =>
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
                    case "MongoDB":
                        break;
                    default:
                        options.UseSqlServer(databaseSettings.ConnectionStrings.SqlServer);
                        break;
                }
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.TrackAll);
            });

            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderItemRepository, OrderItemRepository>();

            services.AddScoped<IUserService, HttpUserService>();
            services.AddScoped<IEmailService, HttpEmailService>();
            services.AddScoped<IWhatsAppService, HttpWhatsAppService>();

            services.AddHttpClient();

            return services;
        }

        public static async Task InitializeDatabaseAsync(this WebApplication app)
        {
            try
            {
                using var scope = app.Services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<OrdersContext>();
                await context.Database.EnsureCreatedAsync();
            }
            catch (Exception ex)
            {
                app.Logger.LogWarning(ex, "Database initialization skipped (expected in test environments)");
            }
        }
    }
}
