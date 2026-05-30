using Microsoft.EntityFrameworkCore;
using RestaurantsMicroServiceApiNet.Domain.Entities;
using RestaurantsMicroServiceApiNet.Infrastructure.Data;

namespace RestaurantsMicroServiceApiNet.Infrastructure.Seed;

public static class SeedData
{
    public static async Task InitializeAsync(RestaurantsContext context)
    {
        if (await context.Restaurants.AnyAsync()) return;

        var restaurant = new Restaurant
        {
            Name = "Pizza Palace",
            Description = "The best pizza in town",
            Address = "123 Main St, City",
            Phone = "+1234567891",
            IsActive = true
        };
        context.Restaurants.Add(restaurant);
        await context.SaveChangesAsync();

        context.MenuItems.AddRange(
            new MenuItem { RestaurantId = restaurant.Id, Name = "Margherita Pizza", Description = "Classic cheese pizza", Price = 12.99m, Category = "Pizza", IsAvailable = true },
            new MenuItem { RestaurantId = restaurant.Id, Name = "Pepperoni Pizza", Description = "Pepperoni and cheese", Price = 14.99m, Category = "Pizza", IsAvailable = true },
            new MenuItem { RestaurantId = restaurant.Id, Name = "Coca Cola", Description = "Refreshing drink", Price = 2.50m, Category = "Drinks", IsAvailable = true }
        );

        var restaurant2 = new Restaurant
        {
            Name = "Burger House",
            Description = "Gourmet burgers and fries",
            Address = "456 Oak Ave, City",
            Phone = "+1234567892",
            IsActive = true
        };
        context.Restaurants.Add(restaurant2);
        await context.SaveChangesAsync();

        context.MenuItems.AddRange(
            new MenuItem { RestaurantId = restaurant2.Id, Name = "Classic Burger", Description = "Beef patty with lettuce and tomato", Price = 9.99m, Category = "Burgers", IsAvailable = true },
            new MenuItem { RestaurantId = restaurant2.Id, Name = "Cheese Burger", Description = "Beef patty with cheese", Price = 11.99m, Category = "Burgers", IsAvailable = true },
            new MenuItem { RestaurantId = restaurant2.Id, Name = "French Fries", Description = "Crispy golden fries", Price = 3.99m, Category = "Sides", IsAvailable = true }
        );

        await context.SaveChangesAsync();
    }
}
