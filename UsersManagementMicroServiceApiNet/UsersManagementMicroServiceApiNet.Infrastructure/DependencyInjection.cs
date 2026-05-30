using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using UsersManagementMicroServiceApiNet.Application;
using UsersManagementMicroServiceApiNet.Application.Interfaces;
using UsersManagementMicroServiceApiNet.Domain;
using UsersManagementMicroServiceApiNet.Infrastructure.Seed;
using UsersManagementMicroServiceApiNet.Infrastructure.Services;

namespace UsersManagementMicroServiceApiNet.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var databaseSettings = configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>()
            ?? throw new InvalidOperationException("Database settings are not configured.");

        services.AddDbContext<UsersManagementContext>(options =>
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

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
               .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
               {
                   ValidateIssuer = false,
                   ValidateAudience = false,
                   ValidateLifetime = true,
                   ValidateIssuerSigningKey = true,
                   IssuerSigningKey = new SymmetricSecurityKey(
                     Encoding.UTF8.GetBytes(configuration["JWTKey"] ?? string.Empty))
               });

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<SecurityHelper>();
        services.AddScoped<IPasswordHasher>(sp => sp.GetRequiredService<SecurityHelper>());
        services.AddHttpClient<IOpenWAService, OpenWAService>();

        return services;
    }

    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        try
        {
                using var scope = app.Services.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<UsersManagementContext>();
                    await context.Database.EnsureCreatedAsync();
                    await SeedData.InitializeAsync(context);
        }
        catch (Exception ex)
        {
            app.Logger.LogWarning(ex, "Database initialization skipped (expected in test environments)");
        }
    }
}
