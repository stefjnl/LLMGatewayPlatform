using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using LLMGateway.Application.Interfaces;
using LLMGateway.Domain.Services;
using LLMGateway.Infrastructure.Services;
using LLMGateway.Infrastructure.Providers;
using LLMGateway.Infrastructure.Persistence;
using LLMGateway.Infrastructure.Persistence.Repositories;
using LLMGateway.Infrastructure.Resilience;

namespace LLMGateway.Infrastructure;

/// <summary>
/// Dependency injection extension methods for the Infrastructure layer
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds Infrastructure layer services to the dependency injection container
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <param name="configuration">The configuration</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Domain Services
        services.AddScoped<IModelRouter, ModelRouter>();
        services.AddScoped<ICostCalculator, CostCalculator>();
        services.AddScoped<ITokenEstimator, TokenEstimator>();

        // NanoGPT Provider
        var nanoGptOptions = configuration.GetSection(NanoGPTOptions.SectionName)
            .Get<NanoGPTOptions>()
            ?? throw new InvalidOperationException("NanoGPT configuration is missing");

        services.AddHttpClient<ILLMProvider, NanoGPTClient>(client =>
        {
            client.BaseAddress = new Uri(nanoGptOptions.BaseUrl);
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {nanoGptOptions.ApiKey}");
            client.Timeout = TimeSpan.FromSeconds(nanoGptOptions.TimeoutSeconds);
        })
        .AddPolicyHandler((serviceProvider, request) =>
        {
            var logger = serviceProvider.GetRequiredService<Microsoft.Extensions.Logging.ILogger<NanoGPTClient>>();
            return PollyPolicies.GetRetryPolicy(logger);
        })
        .AddPolicyHandler(request =>
        {
            return PollyPolicies.GetTimeoutPolicy(nanoGptOptions.TimeoutSeconds);
        });

        // Database
        var connectionString = configuration.GetConnectionString("llmgateway")
            ?? throw new InvalidOperationException("Database connection string is missing");

        services.AddDbContext<GatewayDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Repositories
        services.AddScoped<IRequestLogRepository, RequestLogRepository>();
        
        return services;
    }
}