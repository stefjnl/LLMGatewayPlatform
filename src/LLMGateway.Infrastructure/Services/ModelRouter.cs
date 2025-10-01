using LLMGateway.Domain.Enums;
using LLMGateway.Domain.Services;
using LLMGateway.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace LLMGateway.Infrastructure.Services;

/// <summary>
/// Implementation of the model routing logic with 3-rule selection algorithm.
/// </summary>
public class ModelRouter : IModelRouter
{
    private readonly ILogger<ModelRouter> _logger;

    /// <summary>
    /// Initializes a new instance of the ModelRouter class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public ModelRouter(ILogger<ModelRouter> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Selects the optimal model based on the specified type and estimated token count.
    /// </summary>
    /// <param name="type">The type of model required.</param>
    /// <param name="estimatedTokens">The estimated number of tokens for the request.</param>
    /// <returns>The optimal model name for the request.</returns>
    public ModelName SelectOptimalModel(ModelType type, int estimatedTokens)
    {
        // Rule 1: Type-based selection
        var selectedModel = type switch
        {
            ModelType.Fast => "z-ai/glm-4.6",
            ModelType.Balanced => "z-ai/glm-4.6",
            ModelType.Quality => "deepseek-ai/DeepSeek-V3.1-Terminus",
            ModelType.LargeContext => "moonshotai/Kimi-K2-Instruct-0905",
            _ => "z-ai/glm-4.6"
        };

        // Rule 2: Override for large context (>10K tokens)
        if (estimatedTokens > 10_000)
        {
            selectedModel = "z-ai/glm-4.6"; // Primary large context model
            _logger.LogInformation(
                "Large context detected ({Tokens} tokens), using {Model}",
                estimatedTokens, selectedModel);
        }

        _logger.LogInformation(
            "Selected model: {Model} for type {Type} with {Tokens} estimated tokens",
            selectedModel, type, estimatedTokens);

        return new ModelName(selectedModel);
    }
}