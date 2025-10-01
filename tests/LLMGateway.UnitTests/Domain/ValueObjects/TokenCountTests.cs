using FluentAssertions;
using LLMGateway.Domain.ValueObjects;
using Xunit;

namespace LLMGateway.UnitTests.Domain.ValueObjects;

public class TokenCountTests
{
    [Fact]
    public void TokenCount_WithValidValues_ShouldCreateInstance()
    {
        // Arrange
        int promptTokens = 10;
        int completionTokens = 20;
        
        // Act
        var tokenCount = new TokenCount(promptTokens, completionTokens);
        
        // Assert
        tokenCount.PromptTokens.Should().Be(promptTokens);
        tokenCount.CompletionTokens.Should().Be(completionTokens);
        tokenCount.Total.Should().Be(30);
    }
    
    [Fact]
    public void TokenCount_WithZeroValues_ShouldCreateInstance()
    {
        // Arrange
        int promptTokens = 0;
        int completionTokens = 0;
        
        // Act
        var tokenCount = new TokenCount(promptTokens, completionTokens);
        
        // Assert
        tokenCount.PromptTokens.Should().Be(0);
        tokenCount.CompletionTokens.Should().Be(0);
        tokenCount.Total.Should().Be(0);
    }
    
    [Fact]
    public void TokenCount_WithNegativePromptTokens_ShouldThrowArgumentException()
    {
        // Arrange
        int promptTokens = -1;
        int completionTokens = 20;
        
        // Act
        Action act = () => new TokenCount(promptTokens, completionTokens);
        
        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Prompt tokens cannot be negative*")
            .And.ParamName.Should().Be("promptTokens");
    }
    
    [Fact]
    public void TokenCount_WithNegativeCompletionTokens_ShouldThrowArgumentException()
    {
        // Arrange
        int promptTokens = 10;
        int completionTokens = -1;
        
        // Act
        Action act = () => new TokenCount(promptTokens, completionTokens);
        
        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Completion tokens cannot be negative*")
            .And.ParamName.Should().Be("completionTokens");
    }
    
    [Fact]
    public void TokenCount_WithBothNegativeTokens_ShouldThrowArgumentExceptionForPromptTokens()
    {
        // Arrange
        int promptTokens = -5;
        int completionTokens = -10;
        
        // Act
        Action act = () => new TokenCount(promptTokens, completionTokens);
        
        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Prompt tokens cannot be negative*")
            .And.ParamName.Should().Be("promptTokens");
    }
    
    [Theory]
    [InlineData(1, 1, 2)]
    [InlineData(100, 200, 300)]
    [InlineData(0, 100, 100)]
    [InlineData(100, 0, 100)]
    [InlineData(999, 1, 1000)]
    public void TokenCount_Total_ShouldCalculateCorrectly(int promptTokens, int completionTokens, int expectedTotal)
    {
        // Act
        var tokenCount = new TokenCount(promptTokens, completionTokens);
        
        // Assert
        tokenCount.Total.Should().Be(expectedTotal);
    }
    
    [Fact]
    public void TokenCount_WithSameValues_ShouldBeEqual()
    {
        // Arrange
        var tokenCount1 = new TokenCount(10, 20);
        var tokenCount2 = new TokenCount(10, 20);
        
        // Act & Assert
        tokenCount1.Should().Be(tokenCount2);
        (tokenCount1 == tokenCount2).Should().BeTrue();
    }
    
    [Fact]
    public void TokenCount_WithDifferentValues_ShouldNotBeEqual()
    {
        // Arrange
        var tokenCount1 = new TokenCount(10, 20);
        var tokenCount2 = new TokenCount(20, 10);
        
        // Act & Assert
        tokenCount1.Should().NotBe(tokenCount2);
        (tokenCount1 == tokenCount2).Should().BeFalse();
    }
}