using LLMGateway.Domain.Enums;
using LLMGateway.Domain.ValueObjects;

namespace LLMGateway.Domain.Services;

/// <summary>
/// Defines the contract for model routing logic.
/// </summary>
public interface IModelRouter
{
    /// <summary>
    /// Selects the optimal model based on the specified type and estimated token count.
    /// </summary>
    /// <param name="type">The type of model required.</param>
    /// <param name="estimatedTokens">The estimated number of tokens for the request.</param>
    /// <returns>The optimal model name for the request.</returns>
    ModelName SelectOptimalModel(ModelType type, int estimatedTokens);
}