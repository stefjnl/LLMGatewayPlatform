using LLMGateway.Application.Commands.SendChatCompletion;
using LLMGateway.Application.DTOs;
using LLMGateway.Application.Interfaces;
using LLMGateway.Domain.Entities;
using LLMGateway.Domain.Enums;
using LLMGateway.Domain.Services;
using LLMGateway.Domain.ValueObjects;
using DomainMessage = LLMGateway.Domain.ValueObjects.Message;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;

namespace LLMGateway.UnitTests.Application.Commands.SendChatCompletion;

/// <summary>
/// Unit tests for SendChatCompletionCommandHandler.
/// </summary>
public class SendChatCompletionCommandHandlerTests
{
    private readonly Mock<IModelRouter> _mockRouter;
    private readonly Mock<ICostCalculator> _mockCostCalc;
    private readonly Mock<ITokenEstimator> _mockTokenEstimator;
    private readonly Mock<ILLMProvider> _mockProvider;
    private readonly Mock<IRequestLogRepository> _mockRepo;
    private readonly Mock<ILogger<SendChatCompletionCommandHandler>> _mockLogger;
    private readonly SendChatCompletionCommandHandler _handler;

    public SendChatCompletionCommandHandlerTests()
    {
        _mockRouter = new Mock<IModelRouter>();
        _mockCostCalc = new Mock<ICostCalculator>();
        _mockTokenEstimator = new Mock<ITokenEstimator>();
        _mockProvider = new Mock<ILLMProvider>();
        _mockRepo = new Mock<IRequestLogRepository>();
        _mockLogger = new Mock<ILogger<SendChatCompletionCommandHandler>>();

        _handler = new SendChatCompletionCommandHandler(
            _mockRouter.Object,
            _mockCostCalc.Object,
            _mockTokenEstimator.Object,
            _mockProvider.Object,
            _mockRepo.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ReturnsResponse()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Messages = new[] { new LLMGateway.Application.DTOs.Message { Role = "user", Content = "Hello" } }
        };
        var command = new SendChatCompletionCommand(request);

        _mockTokenEstimator.Setup(x => x.EstimateTokens(It.IsAny<IEnumerable<DomainMessage>>()))
            .Returns(100);
        _mockRouter.Setup(x => x.SelectOptimalModel(It.IsAny<ModelType>(), 100))
            .Returns(new LLMGateway.Domain.ValueObjects.ModelName("test-model"));
        _mockCostCalc.Setup(x => x.CalculateCost(It.IsAny<LLMGateway.Domain.ValueObjects.ModelName>(), It.IsAny<LLMGateway.Domain.ValueObjects.TokenCount>()))
            .Returns(new LLMGateway.Domain.ValueObjects.Cost(0.01m));
        _mockProvider.Setup(x => x.SendChatCompletionAsync(It.IsAny<ChatCompletionRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChatCompletionResponse
            {
                Id = "test-id",
                Object = "chat.completion",
                Created = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                Model = "test-model",
                Choices = new[] { new Choice
                {
                    Index = 0,
                    Message = new LLMGateway.Application.DTOs.Message { Role = "assistant", Content = "Hi!" },
                    FinishReason = "stop"
                }},
                Usage = new Usage { PromptTokens = 10, CompletionTokens = 5, TotalTokens = 15 }
            });

        // Act
        var response = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(response);
        Assert.Equal("test-model", response.Model);
        _mockRepo.Verify(x => x.AddAsync(It.IsAny<RequestLog>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockRepo.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithUserSpecifiedModel_DoesNotCallRouter()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Messages = new[] { new LLMGateway.Application.DTOs.Message { Role = "user", Content = "Hello" } },
            Model = "user-model"
        };
        var command = new SendChatCompletionCommand(request);

        _mockTokenEstimator.Setup(x => x.EstimateTokens(It.IsAny<IEnumerable<DomainMessage>>()))
            .Returns(100);
        _mockCostCalc.Setup(x => x.CalculateCost(It.IsAny<LLMGateway.Domain.ValueObjects.ModelName>(), It.IsAny<LLMGateway.Domain.ValueObjects.TokenCount>()))
            .Returns(new LLMGateway.Domain.ValueObjects.Cost(0.01m));
        _mockProvider.Setup(x => x.SendChatCompletionAsync(It.IsAny<ChatCompletionRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChatCompletionResponse
            {
                Id = "test-id",
                Object = "chat.completion",
                Created = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                Model = "user-model",
                Choices = new[] { new Choice
                {
                    Index = 0,
                    Message = new LLMGateway.Application.DTOs.Message { Role = "assistant", Content = "Hi!" },
                    FinishReason = "stop"
                }},
                Usage = new Usage { PromptTokens = 10, CompletionTokens = 5, TotalTokens = 15 }
            });

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mockRouter.Verify(x => x.SelectOptimalModel(It.IsAny<ModelType>(), It.IsAny<int>()), Times.Never);
        _mockRepo.Verify(x => x.AddAsync(It.IsAny<RequestLog>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockRepo.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}