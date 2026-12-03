using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VCMessaging.Infrastructure.Persistence;

namespace VCMessaging.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<VCMessagingDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }
}