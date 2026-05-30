using Microsoft.Extensions.DependencyInjection;
using OrdersMicroServiceApiNet.Application.Interfaces;
using OrdersMicroServiceApiNet.Application.Services;

namespace OrdersMicroServiceApiNet.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IOrderService, OrderService>();

            return services;
        }
    }
}
