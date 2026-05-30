using CartMicroServiceApiNet.Application.Interfaces;
using CartMicroServiceApiNet.Domain.Interfaces;
using CartMicroServiceApiNet.Infrastructure.Data;
using CartMicroServiceApiNet.Infrastructure.Repositories;
using CartMicroServiceApiNet.Infrastructure.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CartMicroServiceApiNet.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var databaseSettings = configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>() ?? throw new InvalidOperationException("Database settings are not configured.");

            services.AddDbContext<CartContext>(options =>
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

            services.AddScoped<ICartRepository, CartRepository>();
            services.AddScoped<ICartItemRepository, CartItemRepository>();

            services.AddHttpClient<IProductService, HttpProductService>();
            services.AddHttpClient<IEmailService, HttpEmailService>();
            services.AddHttpClient<IAlertService, HttpAlertService>();
            services.AddHttpClient<IHttpOrderService, HttpOrderService>();
            services.AddHttpClient<IHttpPaymentService, HttpPaymentService>();

            return services;
        }

        public static async Task InitializeDatabaseAsync(this WebApplication app)
        {
            try
            {
                using var scope = app.Services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<CartContext>();
                await context.Database.EnsureCreatedAsync();
            }
            catch (Exception ex)
            {
                app.Logger.LogWarning(ex, "Database initialization skipped (expected in test environments)");
            }
        }
    }
}
