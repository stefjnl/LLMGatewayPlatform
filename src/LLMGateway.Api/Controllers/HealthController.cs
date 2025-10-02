using LLMGateway.Application.DTOs;
using LLMGateway.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LLMGateway.Api.Controllers;

/// <summary>
/// Controller for health check endpoints
/// </summary>
[ApiController]
[Route("")]
public class HealthController : ControllerBase
{
    private readonly IHealthCheckService _healthCheckService;
    private readonly ILogger<HealthController> _logger;

    /// <summary>
    /// Initializes a new instance of the HealthController
    /// </summary>
    /// <param name="healthCheckService">The health check service</param>
    /// <param name="logger">The logger instance</param>
    public HealthController(
        IHealthCheckService healthCheckService, 
        ILogger<HealthController> logger)
    {
        _healthCheckService = healthCheckService ?? throw new ArgumentNullException(nameof(healthCheckService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Health check endpoint with database connectivity verification
    /// </summary>
    /// <returns>Health status and component details</returns>
    [HttpGet("health")]
    [ProducesResponseType(typeof(HealthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(HealthResponse), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<HealthResponse>> GetHealth(CancellationToken cancellationToken = default)
    {
        try
        {
            var healthResponse = await _healthCheckService.CheckHealthAsync(cancellationToken);
            
            if (healthResponse.Status == "Healthy")
            {
                _logger.LogDebug("Health check passed - Status: {Status}", healthResponse.Status);
                return Ok(healthResponse);
            }
            else
            {
                _logger.LogWarning("Health check indicates unhealthy state - Status: {Status}", healthResponse.Status);
                return StatusCode(StatusCodes.Status503ServiceUnavailable, healthResponse);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check failed with exception");
            
            var errorResponse = new HealthResponse
            {
                Status = "Unhealthy",
                Timestamp = DateTime.UtcNow,
                Components = new Dictionary<string, HealthComponent>
                {
                    ["System"] = new HealthComponent
                    {
                        Status = "Unhealthy",
                        Description = "Health check service failed",
                        Data = new Dictionary<string, object>
                        {
                            ["Error"] = ex.Message
                        }
                    }
                }
            };
            
            return StatusCode(StatusCodes.Status503ServiceUnavailable, errorResponse);
        }
    }
}