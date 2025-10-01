using LLMGateway.Domain.ValueObjects;
using LLMGateway.Infrastructure.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace LLMGateway.UnitTests.Infrastructure.Services;

/// <summary>
/// Unit tests for the CostCalculator service.
/// </summary>
public class CostCalculatorTests
{
    private readonly Mock<ILogger<CostCalculator>> _loggerMock;
    private readonly CostCalculator _costCalculator;

    public CostCalculatorTests()
    {
        _loggerMock = new Mock<ILogger<CostCalculator>>();
        _costCalculator = new CostCalculator(_loggerMock.Object);
    }

    [Fact]
    public void CalculateCost_WithKnownModel_ReturnsCorrectCost()
    {
        // Arrange
        var model = new ModelName("z-ai/glm-4.6");
        var tokens = new TokenCount(1000, 500); // 1000 prompt, 500 completion tokens

        // Act
        var result = _costCalculator.CalculateCost(model, tokens);

        // Assert
        // Expected: (1000/1000) * 0.0001 + (500/1000) * 0.0002 = 0.0001 + 0.0001 = 0.0002
        Assert.Equal(0.0002m, result.Amount);
    }

    [Fact]
    public void CalculateCost_WithUnknownModel_UsesDefaultRates()
    {
        // Arrange
        var model = new ModelName("unknown-model");
        var tokens = new TokenCount(2000, 1000); // 2000 prompt, 1000 completion tokens

        // Act
        var result = _costCalculator.CalculateCost(model, tokens);

        // Assert
        // Expected: (2000/1000) * 0.0001 + (1000/1000) * 0.0002 = 0.0002 + 0.0002 = 0.0004
        Assert.Equal(0.0004m, result.Amount);
    }
}