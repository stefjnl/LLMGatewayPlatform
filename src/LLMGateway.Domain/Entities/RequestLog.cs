using LLMGateway.Domain.Enums;
using LLMGateway.Domain.ValueObjects;

namespace LLMGateway.Domain.Entities;

/// <summary>
/// Represents a log entry for tracking LLM request processing.
/// </summary>
public class RequestLog
{
    // Required for EF Core
    private RequestLog() { }
    
    /// <summary>
    /// Gets the unique identifier for the request log.
    /// </summary>
    public Guid Id { get; private set; }
    
    /// <summary>
    /// Gets the timestamp when the request was created.
    /// </summary>
    public DateTime Timestamp { get; private set; }
    
    /// <summary>
    /// Gets the model name that was used for the request.
    /// </summary>
    public ModelName ModelUsed { get; private set; } = null!;
    
    /// <summary>
    /// Gets the token count information for the request.
    /// </summary>
    public TokenCount Tokens { get; private set; } = null!;
    
    /// <summary>
    /// Gets the estimated cost of the request.
    /// </summary>
    public Cost EstimatedCost { get; private set; } = null!;
    
    /// <summary>
    /// Gets the duration of the request in milliseconds.
    /// </summary>
    public int DurationMs { get; private set; }
    
    /// <summary>
    /// Gets the current status of the request.
    /// </summary>
    public RequestStatus Status { get; private set; }
    
    /// <summary>
    /// Gets the error message if the request failed.
    /// </summary>
    public string? ErrorMessage { get; private set; }
    
    /// <summary>
    /// Gets the tenant identifier (nullable for Phase 2).
    /// </summary>
    public Guid? TenantId { get; private set; }
    
    /// <summary>
    /// Creates a new RequestLog instance with Pending status.
    /// </summary>
    /// <param name="modelUsed">The model name used for the request.</param>
    /// <param name="tokens">The token count information.</param>
    /// <param name="estimatedCost">The estimated cost of the request.</param>
    /// <returns>A new RequestLog instance with Pending status.</returns>
    public static RequestLog Create(ModelName modelUsed, TokenCount tokens, Cost estimatedCost)
    {
        return new RequestLog
        {
            Id = Guid.NewGuid(),
            Timestamp = DateTime.UtcNow,
            ModelUsed = modelUsed,
            Tokens = tokens,
            EstimatedCost = estimatedCost,
            Status = RequestStatus.Pending, // Start here
            DurationMs = 0
        };
    }
    
    /// <summary>
    /// Marks the request as completed successfully.
    /// </summary>
    /// <param name="durationMs">The duration in milliseconds.</param>
    public void MarkAsCompleted(int durationMs)
    {
        Status = RequestStatus.Success;
        DurationMs = durationMs;
        ErrorMessage = null;
    }
    
    /// <summary>
    /// Marks the request as failed.
    /// </summary>
    /// <param name="errorMessage">The error message describing the failure.</param>
    /// <param name="durationMs">The duration in milliseconds.</param>
    public void MarkAsFailed(string errorMessage, int durationMs)
    {
        Status = RequestStatus.Failed;
        DurationMs = durationMs;
        ErrorMessage = errorMessage;
    }
    
    /// <summary>
    /// Marks the request as partially completed.
    /// </summary>
    /// <param name="durationMs">The duration in milliseconds.</param>
    /// <param name="errorMessage">Optional error message for partial issues.</param>
    public void MarkAsPartialSuccess(int durationMs, string? errorMessage = null)
    {
        Status = RequestStatus.PartialSuccess;
        DurationMs = durationMs;
        ErrorMessage = errorMessage;
    }
    
    /// <summary>
    /// Updates the token count with actual values after API response.
    /// </summary>
    /// <param name="actualTokens">The actual token count from the API response.</param>
    public void UpdateTokens(TokenCount actualTokens)
    {
        Tokens = actualTokens;
    }
}