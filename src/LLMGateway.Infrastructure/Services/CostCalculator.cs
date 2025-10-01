using LLMGateway.Domain.Services;
using LLMGateway.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace LLMGateway.Infrastructure.Services;

/// <summary>
/// Implementation of cost calculation logic with mock pricing for different models.
/// </summary>
public class CostCalculator : ICostCalculator
{
    private readonly ILogger<CostCalculator> _logger;

    // Mock pricing (EUR per 1K tokens)
    private static readonly Dictionary<string, (decimal Prompt, decimal Completion)> ModelPricing = new()
    {
        ["z-ai/glm-4.6"] = (0.0001m, 0.0002m),
        ["deepseek-ai/DeepSeek-V3.1-Terminus"] = (0.0003m, 0.0006m),
        ["moonshotai/Kimi-K2-Instruct-0905"] = (0.0005m, 0.0010m)
    };

    private const decimal DefaultPromptRate = 0.0001m;
    private const decimal DefaultCompletionRate = 0.0002m;

    /// <summary>
    /// Initializes a new instance of the CostCalculator class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public CostCalculator(ILogger<CostCalculator> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Calculates the cost for a given model and token usage.
    /// </summary>
    /// <param name="model">The model name used.</param>
    /// <param name="tokens">The token count information.</param>
    /// <returns>The calculated cost for the request.</returns>
    public Cost CalculateCost(ModelName model, TokenCount tokens)
    {
        var (promptRate, completionRate) = ModelPricing.TryGetValue(model.Value, out var rates)
            ? rates
            : (DefaultPromptRate, DefaultCompletionRate);

        var promptCost = (tokens.PromptTokens / 1000m) * promptRate;
        var completionCost = (tokens.CompletionTokens / 1000m) * completionRate;
        var totalCost = promptCost + completionCost;

        _logger.LogDebug(
            "Calculated cost for {Model}: {PromptTokens} prompt tokens (€{PromptCost}) + {CompletionTokens} completion tokens (€{CompletionCost}) = €{TotalCost}",
            model.Value, tokens.PromptTokens, promptCost, tokens.CompletionTokens, completionCost, totalCost);

        return new Cost(totalCost);
    }
}