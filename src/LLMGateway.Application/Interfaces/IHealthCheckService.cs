using LLMGateway.Application.DTOs;

namespace LLMGateway.Application.Interfaces;

/// <summary>
/// Service for checking application health status
/// </summary>
public interface IHealthCheckService
{
    /// <summary>
    /// Checks the health of the application and its dependencies
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Health response with status and details</returns>
    Task<HealthResponse> CheckHealthAsync(CancellationToken cancellationToken = default);
}