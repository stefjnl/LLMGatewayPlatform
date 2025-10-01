using LLMGateway.Domain.ValueObjects;

namespace LLMGateway.Domain.Services;

/// <summary>
/// Defines the contract for cost calculation logic.
/// </summary>
public interface ICostCalculator
{
    /// <summary>
    /// Calculates the cost for a given model and token usage.
    /// </summary>
    /// <param name="model">The model name used.</param>
    /// <param name="tokens">The token count information.</param>
    /// <returns>The calculated cost for the request.</returns>
    Cost CalculateCost(ModelName model, TokenCount tokens);
}