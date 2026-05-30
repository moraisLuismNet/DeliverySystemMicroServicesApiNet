using Microsoft.Extensions.DependencyInjection;
using PaymentMicroServiceApiNet.Application.Interfaces;
using PaymentMicroServiceApiNet.Application.Services;

namespace PaymentMicroServiceApiNet.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IStripeService, StripeService>();
            return services;
        }
    }
}
