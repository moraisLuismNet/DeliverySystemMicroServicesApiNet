using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using OrdersMicroServiceApiNet.Application.DTOs;
using OrdersMicroServiceApiNet.Domain.Entities;
using OrdersMicroServiceApiNet.Infrastructure.Data;

namespace OrdersMicroServiceApiNet.IntegrationTests;

public class OrdersControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public OrdersControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_Unauthorized_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/Orders");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetById_Unauthorized_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/Orders/1");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

        [Fact]
        public async Task PaymentSuccess_ReturnsOkResult()
        {
            var response = await _client.GetAsync("/api/Orders/payment/success?orderId=1");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var content = await response.Content.ReadAsStringAsync();
            content.Should().Contain("Payment for order #1 completed successfully");
        }

        [Fact]
        public async Task PaymentCancel_ReturnsOkResult()
        {
            var response = await _client.GetAsync("/api/Orders/payment/cancel");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Database_CanCreateAndRetrieveFromInMemoryDb()
        {
            using (var scope = _factory.Services.CreateScope())
            {
                var scopedServices = scope.ServiceProvider;
                var db = scopedServices.GetRequiredService<OrdersContext>();
                db.Database.EnsureCreated();

                var order = new Order
                {
                    UserId = "test@test.com",
                    RestaurantId = 1,
                    Status = "Pending",
                    DeliveryAddress = "123 Test St",
                    TotalAmount = 100.00m,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                db.Orders.Add(order);
                await db.SaveChangesAsync();

                var savedOrder = await db.Orders.FindAsync(order.Id);
                savedOrder.Should().NotBeNull();
                savedOrder!.UserId.Should().Be("test@test.com");
                savedOrder.Status.Should().Be("Pending");
            }
        }
}
