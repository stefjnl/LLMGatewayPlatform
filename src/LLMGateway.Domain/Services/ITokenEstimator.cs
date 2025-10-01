using LLMGateway.Domain.ValueObjects;

namespace LLMGateway.Domain.Services;

/// <summary>
/// Defines the contract for token estimation logic.
/// </summary>
public interface ITokenEstimator
{
    /// <summary>
    /// Estimates the number of tokens for a given collection of messages.
    /// </summary>
    /// <param name="messages">The collection of messages to estimate tokens for.</param>
    /// <returns>The estimated total number of tokens.</returns>
    int EstimateTokens(IEnumerable<Message> messages);
}