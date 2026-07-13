using Keystone.Application.Orders.Interfaces;
using Keystone.Application.Orders.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Keystone.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IOrderService, OrderService>();
        return services;
    }
}
