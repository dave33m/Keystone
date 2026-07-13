using Keystone.Application.Common;
using Keystone.Application.Orders.Interfaces;
using Keystone.Infrastructure.Persistence;
using Keystone.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Keystone.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<KeystoneDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("Keystone")));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<KeystoneDbContext>());
        services.AddScoped<IOrderRepository, OrderRepository>();

        return services;
    }
}
