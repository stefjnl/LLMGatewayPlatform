using LLMGateway.Domain.Enums;
using LLMGateway.Domain.ValueObjects;
using LLMGateway.Infrastructure.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace LLMGateway.UnitTests.Infrastructure.Services;

/// <summary>
/// Unit tests for the ModelRouter service.
/// </summary>
public class ModelRouterTests
{
    private readonly Mock<ILogger<ModelRouter>> _loggerMock;
    private readonly ModelRouter _modelRouter;

    public ModelRouterTests()
    {
        _loggerMock = new Mock<ILogger<ModelRouter>>();
        _modelRouter = new ModelRouter(_loggerMock.Object);
    }

    [Fact]
    public void SelectOptimalModel_WithLargeTokens_ReturnsDeepSeekV31()
    {
        // Arrange
        var modelType = ModelType.Quality;
        var estimatedTokens = 15000; // > 10K tokens

        // Act
        var result = _modelRouter.SelectOptimalModel(modelType, estimatedTokens);

        // Assert
        Assert.Equal("DeepSeek-V3.1", result.Value);
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Large context detected")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public void SelectOptimalModel_WithFastType_ReturnsGlm46()
    {
        // Arrange
        var modelType = ModelType.Fast;
        var estimatedTokens = 5000; // < 10K tokens

        // Act
        var result = _modelRouter.SelectOptimalModel(modelType, estimatedTokens);

        // Assert
        Assert.Equal("z-ai/glm-4.6", result.Value);
    }

    [Fact]
    public void SelectOptimalModel_WithQualityType_ReturnsDeepSeek()
    {
        // Arrange
        var modelType = ModelType.Quality;
        var estimatedTokens = 5000; // < 10K tokens

        // Act
        var result = _modelRouter.SelectOptimalModel(modelType, estimatedTokens);

        // Assert
        Assert.Equal("deepseek-ai/DeepSeek-V3.1-Terminus", result.Value);
    }
}