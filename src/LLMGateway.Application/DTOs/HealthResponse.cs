namespace LLMGateway.Application.DTOs;

/// <summary>
/// Health check response
/// </summary>
public record HealthResponse
{
    /// <summary>
    /// Overall health status
    /// </summary>
    public string Status { get; set; } = "Healthy";

    /// <summary>
    /// Timestamp of the health check
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Version of the application
    /// </summary>
    public string Version { get; set; } = "1.0.0";

    /// <summary>
    /// Details about individual components
    /// </summary>
    public Dictionary<string, HealthComponent> Components { get; set; } = new();

    /// <summary>
    /// Additional information
    /// </summary>
    public Dictionary<string, object> AdditionalInfo { get; set; } = new();
}

/// <summary>
/// Health component status
/// </summary>
public record HealthComponent
{
    /// <summary>
    /// Component status
    /// </summary>
    public string Status { get; set; } = "Healthy";

    /// <summary>
    /// Component description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Response time in milliseconds
    /// </summary>
    public long? ResponseTimeMs { get; set; }

    /// <summary>
    /// Additional data
    /// </summary>
    public Dictionary<string, object> Data { get; set; } = new();
}