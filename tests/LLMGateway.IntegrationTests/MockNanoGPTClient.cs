using LLMGateway.Application.DTOs;
using LLMGateway.Application.Interfaces;

namespace LLMGateway.IntegrationTests;

/// <summary>
/// Mock implementation of ILLMProvider for testing purposes
/// This mock only handles the HTTP boundary - model routing is handled by the real ModelRouter
/// </summary>
public class MockNanoGPTClient : ILLMProvider
{
    public async Task<ChatCompletionResponse> SendChatCompletionAsync(ChatCompletionRequest request, CancellationToken cancellationToken = default)
    {
        // Simulate API latency
        await Task.Delay(100, cancellationToken);
        
        // Create mock response based on request
        // Note: The model should already be determined by the ModelRouter before this method is called
        var response = new ChatCompletionResponse
        {
            Id = Guid.NewGuid().ToString(),
            Object = "chat.completion",
            Created = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            Model = request.Model ?? "glm-4.6", // Use the model as determined by ModelRouter
            Choices = new List<Choice>
            {
                new()
                {
                    Index = 0,
                    Message = new Message
                    {
                        Role = "assistant",
                        Content = $"Mock response for model {request.Model}: {request.Messages?.FirstOrDefault()?.Content ?? "no content"}"
                    },
                    FinishReason = "stop"
                }
            },
            Usage = new Usage
            {
                PromptTokens = EstimateTokens(request),
                CompletionTokens = 50,
                TotalTokens = EstimateTokens(request) + 50
            }
        };

        return response;
    }

    private static int EstimateTokens(ChatCompletionRequest request)
    {
        if (request.Messages == null || !request.Messages.Any())
            return 10;
        
        // Simple token estimation: roughly 4 characters per token
        var totalChars = request.Messages.Sum(m => m.Content?.Length ?? 0);
        return Math.Max(10, totalChars / 4);
    }
}