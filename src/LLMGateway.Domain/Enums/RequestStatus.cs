namespace LLMGateway.Domain.Enums;

/// <summary>
/// Represents the status of a request log entry.
/// </summary>
public enum RequestStatus
{
    /// <summary>
    /// Request has been created but not yet processed.
    /// </summary>
    Pending,
    
    /// <summary>
    /// Request completed successfully.
    /// </summary>
    Success,
    
    /// <summary>
    /// Request failed to complete.
    /// </summary>
    Failed,
    
    /// <summary>
    /// Request partially completed with some issues.
    /// </summary>
    PartialSuccess
}