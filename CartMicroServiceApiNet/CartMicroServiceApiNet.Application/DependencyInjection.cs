using CartMicroServiceApiNet.Application.Interfaces;
using CartMicroServiceApiNet.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CartMicroServiceApiNet.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ICartService, CartService>();
            return services;
        }
    }
}
