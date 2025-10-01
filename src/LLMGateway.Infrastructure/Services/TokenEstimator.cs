using LLMGateway.Domain.Services;
using LLMGateway.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace LLMGateway.Infrastructure.Services;

/// <summary>
/// Implementation of token estimation logic using simple character-based heuristic.
/// </summary>
public class TokenEstimator : ITokenEstimator
{
    private readonly ILogger<TokenEstimator> _logger;

    /// <summary>
    /// Initializes a new instance of the TokenEstimator class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public TokenEstimator(ILogger<TokenEstimator> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Estimates the number of tokens for a given collection of messages.
    /// </summary>
    /// <param name="messages">The collection of messages to estimate tokens for.</param>
    /// <returns>The estimated total number of tokens.</returns>
    public int EstimateTokens(IEnumerable<Message> messages)
    {
        // Simple heuristic: ~4 characters per token
        // Good enough for routing decisions
        var totalChars = messages.Sum(m =>
            (m.Role?.Length ?? 0) +
            (m.Content?.Length ?? 0) +
            10); // Account for message formatting

        var estimatedTokens = totalChars / 4;

        _logger.LogDebug(
            "Estimated {Tokens} tokens from {Chars} characters across {Count} messages",
            estimatedTokens, totalChars, messages.Count());

        return estimatedTokens;
    }
}