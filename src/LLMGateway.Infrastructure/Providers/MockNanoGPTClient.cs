using Microsoft.Extensions.Logging;
using LLMGateway.Application.Interfaces;
using LLMGateway.Application.DTOs;

namespace LLMGateway.Infrastructure.Providers;

/// <summary>
/// Mock implementation of ILLMProvider for testing scenarios
/// </summary>
public class MockNanoGPTClient : ILLMProvider
{
    private readonly ILogger<MockNanoGPTClient> _logger;

    public MockNanoGPTClient(ILogger<MockNanoGPTClient> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Mock implementation that returns a predefined response for testing
    /// </summary>
    public async Task<ChatCompletionResponse> SendChatCompletionAsync(ChatCompletionRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("MockNanoGPTClient: Processing chat completion request");

        // Simulate some processing time
        await Task.Delay(100, cancellationToken);

        // Create a mock response based on the request
        var response = new ChatCompletionResponse
        {
            Id = $"mock-chat-{Guid.NewGuid()}",
            Object = "chat.completion",
            Created = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            Model = request.Model,
            Choices = new List<Choice>
            {
                new Choice
                {
                    Index = 0,
                    Message = new Message
                    {
                        Role = "assistant",
                        Content = $"This is a mock response for model {request.Model}. You sent: {(request.Messages.LastOrDefault()?.Content ?? "empty message")}"
                    },
                    FinishReason = "stop"
                }
            },
            Usage = new Usage
            {
                PromptTokens = request.Messages.Count() * 5, // Mock calculation
                CompletionTokens = 20, // Mock calculation
                TotalTokens = request.Messages.Count() * 5 + 20
            }
        };

        _logger.LogInformation("MockNanoGPTClient: Generated mock response with ID: {ResponseId}", response.Id);
        return response;
    }
}