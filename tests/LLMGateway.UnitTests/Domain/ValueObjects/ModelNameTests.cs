using FluentAssertions;
using LLMGateway.Domain.ValueObjects;
using Xunit;

namespace LLMGateway.UnitTests.Domain.ValueObjects;

public class ModelNameTests
{
    [Fact]
    public void ModelName_WithValidValue_ShouldCreateInstance()
    {
        // Arrange
        string value = "gpt-4";
        
        // Act
        var modelName = new ModelName(value);
        
        // Assert
        modelName.Value.Should().Be(value);
    }
    
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\n")]
    [InlineData("\r")]
    [InlineData(null!)]
    public void ModelName_WithEmptyOrWhitespaceValue_ShouldThrowArgumentException(string value)
    {
        // Act
        Action act = () => new ModelName(value);
        
        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Model name cannot be empty or whitespace*")
            .And.ParamName.Should().Be("value");
    }
    
    [Theory]
    [InlineData("gpt-3.5-turbo")]
    [InlineData("claude-3-opus")]
    [InlineData("llama-2-70b")]
    [InlineData("gemini-pro")]
    [InlineData("GPT-4")] // Case sensitive
    [InlineData("model_with_underscores")]
    [InlineData("model-with-dashes")]
    [InlineData("model.with.dots")]
    [InlineData("123model")] // Numbers allowed
    public void ModelName_WithVariousValidFormats_ShouldCreateInstance(string value)
    {
        // Act
        var modelName = new ModelName(value);
        
        // Assert
        modelName.Value.Should().Be(value);
    }
    
    [Fact]
    public void ModelName_WithSameValue_ShouldBeEqual()
    {
        // Arrange
        var modelName1 = new ModelName("gpt-4");
        var modelName2 = new ModelName("gpt-4");
        
        // Act & Assert
        modelName1.Should().Be(modelName2);
        (modelName1 == modelName2).Should().BeTrue();
    }
    
    [Fact]
    public void ModelName_WithDifferentValues_ShouldNotBeEqual()
    {
        // Arrange
        var modelName1 = new ModelName("gpt-4");
        var modelName2 = new ModelName("gpt-3.5-turbo");
        
        // Act & Assert
        modelName1.Should().NotBe(modelName2);
        (modelName1 == modelName2).Should().BeFalse();
    }
    
    [Fact]
    public void ModelName_ToString_ShouldReturnValue()
    {
        // Arrange
        string value = "claude-3-opus";
        var modelName = new ModelName(value);
        
        // Act & Assert
        modelName.ToString().Should().Be(value);
    }
    
    [Fact]
    public void ModelName_WithCaseSensitiveValues_ShouldBeDifferent()
    {
        // Arrange
        var modelName1 = new ModelName("GPT-4");
        var modelName2 = new ModelName("gpt-4");
        
        // Act & Assert
        modelName1.Should().NotBe(modelName2);
        modelName1.Value.Should().Be("GPT-4");
        modelName2.Value.Should().Be("gpt-4");
    }
    
    [Fact]
    public void ModelName_WithLongValue_ShouldCreateInstance()
    {
        // Arrange
        string longValue = "very-long-model-name-with-many-parts-and-numbers-12345";
        
        // Act
        var modelName = new ModelName(longValue);
        
        // Assert
        modelName.Value.Should().Be(longValue);
    }
}