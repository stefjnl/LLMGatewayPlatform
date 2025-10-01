namespace LLMGateway.Application.DTOs;

/// <summary>
/// Represents a chat completion response compliant with NanoGPT API contract.
/// </summary>
public class ChatCompletionResponse
{
    /// <summary>
    /// Gets or sets the unique identifier for the response.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Gets or sets the object type (e.g., "chat.completion").
    /// </summary>
    public required string Object { get; init; }

    /// <summary>
    /// Gets or sets the creation timestamp as Unix timestamp.
    /// </summary>
    public required long Created { get; init; }

    /// <summary>
    /// Gets or sets the model used for the response.
    /// </summary>
    public required string Model { get; init; }

    /// <summary>
    /// Gets or sets the choices in the response.
    /// </summary>
    public required IEnumerable<Choice> Choices { get; init; }

    /// <summary>
    /// Gets or sets the usage information.
    /// </summary>
    public required Usage Usage { get; init; }
}