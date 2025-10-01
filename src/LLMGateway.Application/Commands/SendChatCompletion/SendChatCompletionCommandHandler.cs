using LLMGateway.Application.DTOs;
using LLMGateway.Application.Interfaces;
using LLMGateway.Domain.Entities;
using LLMGateway.Domain.Enums;
using LLMGateway.Domain.Services;
using LLMGateway.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace LLMGateway.Application.Commands.SendChatCompletion;

/// <summary>
/// Handles SendChatCompletionCommand with full orchestration of domain services.
/// </summary>
public class SendChatCompletionCommandHandler 
    : IRequestHandler<SendChatCompletionCommand, ChatCompletionResponse>
{
    private readonly IModelRouter _modelRouter;
    private readonly ICostCalculator _costCalculator;
    private readonly ITokenEstimator _tokenEstimator;
    private readonly ILLMProvider _llmProvider;
    private readonly IRequestLogRepository _repository;
    private readonly ILogger<SendChatCompletionCommandHandler> _logger;

    public SendChatCompletionCommandHandler(
        IModelRouter modelRouter,
        ICostCalculator costCalculator,
        ITokenEstimator tokenEstimator,
        ILLMProvider llmProvider,
        IRequestLogRepository repository,
        ILogger<SendChatCompletionCommandHandler> logger)
    {
        _modelRouter = modelRouter;
        _costCalculator = costCalculator;
        _tokenEstimator = tokenEstimator;
        _llmProvider = llmProvider;
        _repository = repository;
        _logger = logger;
    }

    public async Task<ChatCompletionResponse> Handle(
        SendChatCompletionCommand command,
        CancellationToken cancellationToken)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var request = command.Request;

        try
        {
            // 1. Convert DTO messages to Domain messages for token estimation
            var domainMessages = request.Messages.Select(m => 
                new Domain.ValueObjects.Message(m.Role, m.Content));
            
            // 2. Estimate tokens
            var estimatedTokens = _tokenEstimator.EstimateTokens(domainMessages);
            _logger.LogInformation("Estimated {Tokens} tokens for request", estimatedTokens);

            // 3. Route to optimal model (user-specified or auto-select)
            var modelType = DetermineModelType(request, estimatedTokens);
            var selectedModel = string.IsNullOrEmpty(request.Model)
                ? _modelRouter.SelectOptimalModel(modelType, estimatedTokens)
                : new ModelName(request.Model);

            _logger.LogInformation("Selected model: {Model}", selectedModel.Value);

            // 4. Create request log with Pending status
            var tokenCount = new TokenCount(estimatedTokens, 0); // Completion unknown yet
            var estimatedCost = _costCalculator.CalculateCost(selectedModel, tokenCount);
            var requestLog = RequestLog.Create(selectedModel, tokenCount, estimatedCost);

            // 5. Call LLM provider with model override
            var requestWithModel = new ChatCompletionRequest
            {
                Messages = request.Messages,
                Model = selectedModel.Value,
                MaxTokens = request.MaxTokens,
                Temperature = request.Temperature,
                TopP = request.TopP,
                Stream = request.Stream
            };
            var response = await _llmProvider.SendChatCompletionAsync(requestWithModel, cancellationToken);

            stopwatch.Stop();

            // 6. Update request log with actual usage
            var actualTokens = new TokenCount(
                response.Usage.PromptTokens,
                response.Usage.CompletionTokens);
            var actualCost = _costCalculator.CalculateCost(selectedModel, actualTokens);
            
            requestLog = RequestLog.Create(selectedModel, actualTokens, actualCost);
            requestLog.MarkAsCompleted((int)stopwatch.ElapsedMilliseconds);

            // 7. Persist log
            await _repository.AddAsync(requestLog, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Request completed: {Model}, {Tokens} tokens, {Cost} EUR, {Duration}ms",
                selectedModel.Value, actualTokens.Total, actualCost.Amount, stopwatch.ElapsedMilliseconds);

            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Request failed after {Duration}ms", stopwatch.ElapsedMilliseconds);
            
            // TODO: Implement fallback logic in Phase 2
            throw;
        }
    }

    private static ModelType DetermineModelType(ChatCompletionRequest request, int estimatedTokens)
    {
        // Simple heuristic for MVP
        if (estimatedTokens > 10_000) return ModelType.LargeContext;
        if (request.Temperature >= 0.8) return ModelType.Quality;
        return ModelType.Fast;
    }
}