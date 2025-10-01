namespace LLMGateway.Application.DTOs;

/// <summary>
/// Represents a choice in a chat completion response compliant with NanoGPT API contract.
/// </summary>
public class Choice
{
    /// <summary>
    /// Gets or sets the index of the choice.
    /// </summary>
    public required int Index { get; init; }

    /// <summary>
    /// Gets or sets the message in the choice.
    /// </summary>
    public required Message Message { get; init; }

    /// <summary>
    /// Gets or sets the finish reason (e.g., "stop", "length", "content_filter").
    /// </summary>
    public required string FinishReason { get; init; }
}