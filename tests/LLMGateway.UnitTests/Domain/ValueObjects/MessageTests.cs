using FluentAssertions;
using LLMGateway.Domain.ValueObjects;
using Xunit;

namespace LLMGateway.UnitTests.Domain.ValueObjects;

public class MessageTests
{
    [Fact]
    public void Message_WithValidRoleAndContent_ShouldCreateInstance()
    {
        // Arrange
        string role = "user";
        string content = "Hello, world!";
        
        // Act
        var message = new Message(role, content);
        
        // Assert
        message.Role.Should().Be(role);
        message.Content.Should().Be(content);
    }
    
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\n")]
    [InlineData("\r")]
    [InlineData(null!)]
    public void Message_WithEmptyOrWhitespaceRole_ShouldThrowArgumentException(string role)
    {
        // Arrange
        string content = "Some content";
        
        // Act
        Action act = () => new Message(role, content);
        
        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Role cannot be empty or whitespace*")
            .And.ParamName.Should().Be("role");
    }
    
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\n")]
    [InlineData("\r")]
    [InlineData(null!)]
    public void Message_WithEmptyContent_ShouldCreateInstance(string content)
    {
        // Arrange
        string role = "assistant";
        
        // Act
        var message = new Message(role, content);
        
        // Assert
        message.Role.Should().Be(role);
        message.Content.Should().Be(content ?? string.Empty);
    }
    
    [Theory]
    [InlineData("user", "Hello")]
    [InlineData("assistant", "I can help you")]
    [InlineData("system", "You are a helpful assistant")]
    [InlineData("function", "Function call result")]
    [InlineData("tool", "Tool response")]
    public void Message_WithVariousRoles_ShouldCreateInstance(string role, string content)
    {
        // Act
        var message = new Message(role, content);
        
        // Assert
        message.Role.Should().Be(role);
        message.Content.Should().Be(content);
    }
    
    [Fact]
    public void Message_WithSameRoleAndContent_ShouldBeEqual()
    {
        // Arrange
        var message1 = new Message("user", "Hello");
        var message2 = new Message("user", "Hello");
        
        // Act & Assert
        message1.Should().Be(message2);
        (message1 == message2).Should().BeTrue();
    }
    
    [Fact]
    public void Message_WithDifferentRoles_ShouldNotBeEqual()
    {
        // Arrange
        var message1 = new Message("user", "Hello");
        var message2 = new Message("assistant", "Hello");
        
        // Act & Assert
        message1.Should().NotBe(message2);
        (message1 == message2).Should().BeFalse();
    }
    
    [Fact]
    public void Message_WithDifferentContent_ShouldNotBeEqual()
    {
        // Arrange
        var message1 = new Message("user", "Hello");
        var message2 = new Message("user", "Hi");
        
        // Act & Assert
        message1.Should().NotBe(message2);
        (message1 == message2).Should().BeFalse();
    }
    
    [Fact]
    public void Message_WithNullContent_ShouldTreatAsEmptyString()
    {
        // Arrange
        string role = "user";
        string? content = null;
        
        // Act
        var message = new Message(role, content!);
        
        // Assert
        message.Role.Should().Be(role);
        message.Content.Should().Be(string.Empty);
    }
    
    [Fact]
    public void Message_WithLongContent_ShouldCreateInstance()
    {
        // Arrange
        string role = "user";
        string longContent = new string('A', 10000);
        
        // Act
        var message = new Message(role, longContent);
        
        // Assert
        message.Role.Should().Be(role);
        message.Content.Should().Be(longContent);
    }
    
    [Fact]
    public void Message_WithSpecialCharactersInContent_ShouldCreateInstance()
    {
        // Arrange
        string role = "user";
        string content = "Hello 世界! 🌍 Special chars: @#$%^&*()";
        
        // Act
        var message = new Message(role, content);
        
        // Assert
        message.Role.Should().Be(role);
        message.Content.Should().Be(content);
    }
    
    [Fact]
    public void Message_WithCaseSensitiveRoles_ShouldBeDifferent()
    {
        // Arrange
        var message1 = new Message("User", "Hello");
        var message2 = new Message("user", "Hello");
        
        // Act & Assert
        message1.Should().NotBe(message2);
        message1.Role.Should().Be("User");
        message2.Role.Should().Be("user");
    }
}