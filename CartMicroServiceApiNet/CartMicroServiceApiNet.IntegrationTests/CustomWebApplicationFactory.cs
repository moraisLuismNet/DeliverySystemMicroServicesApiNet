using CartMicroServiceApiNet.Application.DTOs;
using CartMicroServiceApiNet.Application.Interfaces;
using CartMicroServiceApiNet.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace CartMicroServiceApiNet.IntegrationTests
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly string _dbName = Guid.NewGuid().ToString();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((context, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["JWTKey"] = "TestKey_AtLeast32CharactersLongForSecurity!",
                    ["Microservices:RestaurantsApi"] = "http://localhost:9999",
                    ["Microservices:NotificationApi"] = "http://localhost:9999",
                    ["DatabaseSettings:Provider"] = "SQLite",
                    ["DatabaseSettings:ConnectionStrings:SQLite"] = $"Data Source={_dbName}.db;",
                    ["DatabaseSettings:ConnectionStrings:SqlServer"] = "",
                    ["DatabaseSettings:ConnectionStrings:MySQL"] = "",
                    ["DatabaseSettings:ConnectionStrings:PostgreSQL"] = "",
                    ["DatabaseSettings:ConnectionStrings:MongoDB"] = ""
                });
            });

            builder.ConfigureServices((context, services) =>
            {
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<CartContext>));
                if (descriptor != null) services.Remove(descriptor);

                var ctxDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(CartContext));
                if (ctxDescriptor != null) services.Remove(ctxDescriptor);

                services.AddDbContext<CartContext>(options =>
                {
                    options.UseSqlite($"Data Source={_dbName}.db;");
                });

                var httpClientDescriptor = services.SingleOrDefault(d =>
                    d.ServiceType == typeof(IHttpClientFactory));
                if (httpClientDescriptor != null) services.Remove(httpClientDescriptor);

                var productServiceDescriptor = services.SingleOrDefault(d =>
                    d.ServiceType == typeof(IProductService));
                if (productServiceDescriptor != null) services.Remove(productServiceDescriptor);

                var emailServiceDescriptor = services.SingleOrDefault(d =>
                    d.ServiceType == typeof(IEmailService));
                if (emailServiceDescriptor != null) services.Remove(emailServiceDescriptor);

                var mockProductService = new Mock<IProductService>();
                mockProductService.Setup(p => p.GetProductById(It.IsAny<int>()))
                    .ReturnsAsync(new MenuItemDTO
                    {
                        Id = 1,
                        Name = "Test Burger",
                        Price = 12.99m,
                        Stock = 50,
                        IsAvailable = true
                    });
                mockProductService.Setup(p => p.EnrichCartDTO(It.IsAny<CartDTO>()))
                    .Returns(Task.CompletedTask);
                mockProductService.Setup(p => p.EnrichCartItemDTO(It.IsAny<CartItemDTO>()))
                    .Returns(Task.CompletedTask);
                services.AddScoped(_ => mockProductService.Object);

                var mockEmailService = new Mock<IEmailService>();
                services.AddScoped(_ => mockEmailService.Object);

                var tempSp = services.BuildServiceProvider();
                using var tempScope = tempSp.CreateScope();
                var db = tempScope.ServiceProvider.GetRequiredService<CartContext>();
                db.Database.EnsureCreated();
            });
        }
    }
}
