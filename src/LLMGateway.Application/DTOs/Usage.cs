namespace LLMGateway.Application.DTOs;

/// <summary>
/// Represents token usage information in a chat completion response compliant with NanoGPT API contract.
/// </summary>
public class Usage
{
    /// <summary>
    /// Gets or sets the number of prompt tokens used.
    /// </summary>
    public required int PromptTokens { get; init; }

    /// <summary>
    /// Gets or sets the number of completion tokens used.
    /// </summary>
    public required int CompletionTokens { get; init; }

    /// <summary>
    /// Gets or sets the total number of tokens used.
    /// </summary>
    public required int TotalTokens { get; init; }
}