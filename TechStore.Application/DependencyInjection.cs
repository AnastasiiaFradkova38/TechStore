using Microsoft.Extensions.DependencyInjection;
using TechStore.Application.Services;

namespace TechStore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICartService, CartService>();
        return services;
    }
}