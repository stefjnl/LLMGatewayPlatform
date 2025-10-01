namespace LLMGateway.Domain.ValueObjects;

/// <summary>
/// Represents the token count for a request with prompt and completion breakdown.
/// </summary>
public record TokenCount
{
    /// <summary>
    /// Gets the number of prompt tokens used.
    /// </summary>
    public int PromptTokens { get; init; }
    
    /// <summary>
    /// Gets the number of completion tokens used.
    /// </summary>
    public int CompletionTokens { get; init; }
    
    /// <summary>
    /// Gets the total number of tokens (prompt + completion).
    /// </summary>
    public int Total => PromptTokens + CompletionTokens;
    
    /// <summary>
    /// Initializes a new instance of the TokenCount class.
    /// </summary>
    /// <param name="promptTokens">The number of prompt tokens.</param>
    /// <param name="completionTokens">The number of completion tokens.</param>
    /// <exception cref="ArgumentException">Thrown when promptTokens or completionTokens are negative.</exception>
    public TokenCount(int promptTokens, int completionTokens)
    {
        if (promptTokens < 0) 
            throw new ArgumentException("Prompt tokens cannot be negative", nameof(promptTokens));
        if (completionTokens < 0) 
            throw new ArgumentException("Completion tokens cannot be negative", nameof(completionTokens));
            
        PromptTokens = promptTokens;
        CompletionTokens = completionTokens;
    }
}