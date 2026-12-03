using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VCMessaging.Infrastructure.Persistence;
using VCMessaging.Application.Contracts;
using VCMessaging.Infrastructure.Repositories;

namespace VCMessaging.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<VCMessagingDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ITemplateRepository, TemplateRepository>();

        return services;
    }
}