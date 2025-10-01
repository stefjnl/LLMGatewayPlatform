namespace LLMGateway.Application.DTOs;

/// <summary>
/// Represents a message in a chat completion request/response (DTO version - different from Domain.Message).
/// </summary>
public class Message
{
    /// <summary>
    /// Gets or sets the role of the message sender (e.g., "user", "assistant", "system").
    /// </summary>
    public required string Role { get; init; }

    /// <summary>
    /// Gets or sets the content of the message.
    /// </summary>
    public required string Content { get; init; }
}