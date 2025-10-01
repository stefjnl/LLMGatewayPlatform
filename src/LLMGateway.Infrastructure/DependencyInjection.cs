using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Polly;
using Polly.Extensions.Http;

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
        // Add DbContext
        var connectionString = configuration.GetConnectionString("llmgateway");
        services.AddDbContext<LLMGatewayDbContext>(options =>
            options.UseNpgsql(connectionString));
        
        // Add HTTP clients with Polly resilience
        services.AddHttpClient("LLMProvider")
            .AddTransientHttpErrorPolicy(p => 
                p.WaitAndRetryAsync(3, _ => TimeSpan.FromMilliseconds(600)));
        
        // Add Infrastructure services
        // TODO: Add specific infrastructure services here as they are created
        
        return services;
    }
}