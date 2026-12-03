using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VCMessaging.Application.Contracts;
using VCMessaging.Infrastructure.Messaging;
using VCMessaging.Infrastructure.Persistence;
using VCMessaging.Infrastructure.Repositories;

namespace VCMessaging.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        IConfiguration configuration)
    {
        services.AddDbContext<VCMessagingDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ITemplateRepository, TemplateRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();

        var accessKey = configuration["MessageBird:AccessKey"];

        // without access key, use the fake provider, so nothing is sent and nothing costs money
        if (string.IsNullOrWhiteSpace(accessKey))
        {
            services.AddSingleton<IMessageProvider, FakeMessageProvider>();
            return services;
        }

        services.AddHttpClient<IMessageProvider, MessageBirdProvider>(client =>
        {
            client.BaseAddress = new Uri(configuration["MessageBird:BaseUrl"]!);
            client.Timeout = TimeSpan.FromSeconds(int.Parse(configuration["MessageBird:TimeoutSeconds"]!));
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessKey}");
        });

        return services;
    }
}