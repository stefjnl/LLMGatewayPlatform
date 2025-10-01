using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using FluentValidation;

namespace LLMGateway.Application;

/// <summary>
/// Dependency injection extension methods for the Application layer
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds Application layer services to the dependency injection container
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Add MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        
        // Add FluentValidation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        
        // Add Application services
        // TODO: Add specific application services here as they are created
        
        return services;
    }
}