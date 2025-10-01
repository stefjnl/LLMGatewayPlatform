namespace LLMGateway.Domain.ValueObjects;

/// <summary>
/// Represents a chat message with role and content for token estimation.
/// </summary>
public record Message
{
    /// <summary>
    /// Gets the role of the message sender (e.g., "user", "assistant", "system").
    /// </summary>
    public string Role { get; init; }
    
    /// <summary>
    /// Gets the content of the message. Can be empty for function calling scenarios.
    /// </summary>
    public string Content { get; init; }
    
    /// <summary>
    /// Initializes a new instance of the Message class.
    /// </summary>
    /// <param name="role">The role of the message sender.</param>
    /// <param name="content">The content of the message. Can be empty.</param>
    /// <exception cref="ArgumentException">Thrown when role is null, empty, or whitespace.</exception>
    public Message(string role, string content)
    {
        if (string.IsNullOrWhiteSpace(role))
            throw new ArgumentException("Role cannot be empty or whitespace", nameof(role));
        
        // Content can be empty - don't validate it (valid for function calling)
        Role = role;
        Content = content ?? string.Empty; // Null-safe
    }
}