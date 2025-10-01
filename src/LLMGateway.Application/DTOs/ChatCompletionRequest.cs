namespace LLMGateway.Application.DTOs;

/// <summary>
/// Represents a chat completion request compliant with NanoGPT API contract.
/// </summary>
public class ChatCompletionRequest
{
    /// <summary>
    /// Gets or sets the messages in the conversation.
    /// </summary>
    public required IEnumerable<Message> Messages { get; init; }

    /// <summary>
    /// Gets or sets the model to use for the request. Optional - router decides if null.
    /// </summary>
    public string? Model { get; init; }

    /// <summary>
    /// Gets or sets the maximum number of tokens to generate.
    /// </summary>
    public int? MaxTokens { get; init; }

    /// <summary>
    /// Gets or sets the temperature for sampling (0.0 to 2.0).
    /// </summary>
    public double? Temperature { get; init; }

    /// <summary>
    /// Gets or sets the top_p for nucleus sampling (0.0 to 1.0).
    /// </summary>
    public double? TopP { get; init; }

    /// <summary>
    /// Gets or sets whether to stream the response. MVP: false only.
    /// </summary>
    public bool? Stream { get; init; }
}