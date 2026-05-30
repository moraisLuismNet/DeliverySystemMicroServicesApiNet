using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PaymentMicroServiceApiNet.Application.Interfaces;
using PaymentMicroServiceApiNet.Infrastructure.Services;

namespace PaymentMicroServiceApiNet.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<IStripeProvider, StripeProvider>();
            services.AddHttpClient<IOrderService, HttpOrderService>();
            services.AddHttpClient<IEmailService, HttpEmailService>();
            return services;
        }
    }
}
