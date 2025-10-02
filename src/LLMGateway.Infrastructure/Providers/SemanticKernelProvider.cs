using LLMGateway.Application.DTOs;
using LLMGateway.Application.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

#pragma warning disable SKEXP0010 // Type is for evaluation purposes only and is subject to change or removal in future updates.

namespace LLMGateway.Infrastructure.Providers;

public class SemanticKernelProvider : ILLMProvider
{
    private readonly Kernel _kernel;
    private readonly IChatCompletionService _chatService;
    private readonly ILogger<SemanticKernelProvider> _logger;
    private readonly NanoGPTOptions _options;

    public SemanticKernelProvider(
        IOptions<NanoGPTOptions> options,
        ILogger<SemanticKernelProvider> logger)
    {
        _logger = logger;
        _options = options.Value;

        var builder = Kernel.CreateBuilder();
        builder.AddOpenAIChatCompletion(
            modelId: _options.Model,
            apiKey: _options.ApiKey,
            endpoint: new Uri(_options.BaseUrl));

        _kernel = builder.Build();
        _chatService = _kernel.GetRequiredService<IChatCompletionService>();

        _logger.LogInformation("SemanticKernelProvider initialized with endpoint: {Endpoint}", _options.BaseUrl);
    }

    public async Task<ChatCompletionResponse> SendChatCompletionAsync(
        LLMGateway.Application.Interfaces.ChatHistory chatHistory,
        string? modelId = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Sending chat completion request with {MessageCount} messages", chatHistory.Count);

        try
        {
            // Convert custom ChatHistory to Semantic Kernel ChatHistory
            var skChatHistory = new Microsoft.SemanticKernel.ChatCompletion.ChatHistory();
            foreach (var message in chatHistory.Messages)
            {
                if (message.Role == "user")
                    skChatHistory.AddUserMessage(message.Content);
                else if (message.Role == "assistant")
                    skChatHistory.AddAssistantMessage(message.Content);
                else if (message.Role == "system")
                    skChatHistory.AddSystemMessage(message.Content);
            }

            var response = await _chatService.GetChatMessageContentAsync(
                skChatHistory,
                kernel: _kernel,
                cancellationToken: cancellationToken);

            _logger.LogInformation("Chat completion received: {Content}", response.Content?.Substring(0, Math.Min(50, response.Content?.Length ?? 0)));

            // Convert Semantic Kernel response back to ChatCompletionResponse
            var chatResponse = new ChatCompletionResponse
            {
                Id = Guid.NewGuid().ToString(),
                Object = "chat.completion",
                Created = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                Model = modelId ?? _options.Model,
                Choices = new List<Choice>
                {
                    new()
                    {
                        Index = 0,
                        Message = new Message
                        {
                            Role = "assistant",
                            Content = response.Content ?? string.Empty
                        },
                        FinishReason = "stop"
                    }
                },
                Usage = new Usage
                {
                    PromptTokens = 0, // Semantic Kernel doesn't expose token counts easily
                    CompletionTokens = 0,
                    TotalTokens = 0
                }
            };

            return chatResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Semantic Kernel chat completion");
            throw;
        }
    }
}