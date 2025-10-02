using LLMGateway.Application.DTOs;
using LLMGateway.Application.Interfaces;
using LLMGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LLMGateway.Infrastructure.Services;

/// <summary>
/// Implementation of health check service
/// </summary>
public class HealthCheckService : IHealthCheckService
{
    private readonly GatewayDbContext _dbContext;
    private readonly ILogger<HealthCheckService> _logger;

    public HealthCheckService(GatewayDbContext dbContext, ILogger<HealthCheckService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Checks the health of the application and its dependencies
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Health response with status and details</returns>
    public async Task<HealthResponse> CheckHealthAsync(CancellationToken cancellationToken = default)
    {
        var response = new HealthResponse
        {
            Timestamp = DateTime.UtcNow,
            Components = new Dictionary<string, HealthComponent>()
        };

        var overallHealthy = true;

        // Check database connectivity
        var databaseHealth = await CheckDatabaseHealthAsync(cancellationToken);
        response.Components["Database"] = databaseHealth;
        
        if (databaseHealth.Status != "Healthy")
        {
            overallHealthy = false;
        }

        // Check memory usage
        var memoryHealth = CheckMemoryHealth();
        response.Components["Memory"] = memoryHealth;
        
        if (memoryHealth.Status != "Healthy")
        {
            overallHealthy = false;
        }

        // Set overall status
        response.Status = overallHealthy ? "Healthy" : "Unhealthy";

        // Add additional info
        response.AdditionalInfo["Environment"] = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown";
        response.AdditionalInfo["MachineName"] = Environment.MachineName;
        response.AdditionalInfo["ProcessId"] = Environment.ProcessId;

        _logger.LogInformation("Health check completed with status: {Status}", response.Status);

        return response;
    }

    /// <summary>
    /// Checks database connectivity
    /// </summary>
    private async Task<HealthComponent> CheckDatabaseHealthAsync(CancellationToken cancellationToken)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        
        try
        {
            // Simple database connectivity check
            await _dbContext.Database.CanConnectAsync(cancellationToken);
            
            // Try to execute a simple query - only for relational databases
            if (_dbContext.Database.IsRelational())
            {
                await _dbContext.Database.ExecuteSqlRawAsync("SELECT 1", cancellationToken);
            }
            
            stopwatch.Stop();
            
            return new HealthComponent
            {
                Status = "Healthy",
                Description = "Database connection is working",
                ResponseTimeMs = stopwatch.ElapsedMilliseconds,
                Data = new Dictionary<string, object>
                {
                    ["Provider"] = _dbContext.Database.ProviderName ?? "Unknown"
                }
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            
            _logger.LogError(ex, "Database health check failed");
            
            return new HealthComponent
            {
                Status = "Unhealthy",
                Description = $"Database connection failed: {ex.Message}",
                ResponseTimeMs = stopwatch.ElapsedMilliseconds,
                Data = new Dictionary<string, object>
                {
                    ["Provider"] = _dbContext.Database.ProviderName ?? "Unknown",
                    ["Error"] = ex.Message
                }
            };
        }
    }

    /// <summary>
    /// Checks memory usage
    /// </summary>
    private HealthComponent CheckMemoryHealth()
    {
        var memoryUsage = GC.GetTotalMemory(false);
        var memoryUsageMB = memoryUsage / (1024.0 * 1024.0);
        
        // Consider unhealthy if using more than 500MB
        var isHealthy = memoryUsageMB < 500;
        
        return new HealthComponent
        {
            Status = isHealthy ? "Healthy" : "Warning",
            Description = $"Memory usage: {memoryUsageMB:F2} MB",
            Data = new Dictionary<string, object>
            {
                ["MemoryUsageMB"] = Math.Round(memoryUsageMB, 2),
                ["MemoryUsageBytes"] = memoryUsage
            }
        };
    }
}