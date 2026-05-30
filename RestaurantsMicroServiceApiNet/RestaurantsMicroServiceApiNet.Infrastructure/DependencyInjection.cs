using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RestaurantsMicroServiceApiNet.Domain.Interfaces;
using RestaurantsMicroServiceApiNet.Infrastructure.Data;
using RestaurantsMicroServiceApiNet.Infrastructure.Repositories;
using RestaurantsMicroServiceApiNet.Infrastructure.Seed;

namespace RestaurantsMicroServiceApiNet.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var databaseSettings = configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>() ?? throw new InvalidOperationException("Database settings are not configured.");

            services.AddDbContext<RestaurantsContext>(options =>
            {
                switch (databaseSettings.Provider)
                {
                    case "SqlServer":
                        options.UseSqlServer(databaseSettings.ConnectionStrings.SqlServer,
                            sqlServerOptionsAction: sqlOptions =>
                            {
                                sqlOptions.EnableRetryOnFailure(
                                    maxRetryCount: 5,
                                    maxRetryDelay: TimeSpan.FromSeconds(30),
                                    errorNumbersToAdd: null);
                            });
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
                        throw new ArgumentException("Unsupported database provider");
                }
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.TrackAll);
            });

            services.AddScoped<IRestaurantRepository, RestaurantRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IMenuItemRepository, MenuItemRepository>();

            return services;
        }

        public static async Task InitializeDatabaseAsync(this WebApplication app)
        {
            try
            {
                using var scope = app.Services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<RestaurantsContext>();
                await context.Database.EnsureCreatedAsync();
                await SeedData.InitializeAsync(context);
            }
            catch (Exception ex)
            {
                app.Logger.LogWarning(ex, "Database initialization skipped (expected in test environments)");
            }
        }
    }
}
