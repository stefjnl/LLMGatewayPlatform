using FluentAssertions;
using LLMGateway.Domain.ValueObjects;
using Xunit;

namespace LLMGateway.UnitTests.Domain.ValueObjects;

public class CostTests
{
    [Fact]
    public void Cost_WithValidAmount_ShouldCreateInstance()
    {
        // Arrange
        decimal amount = 10.50m;
        
        // Act
        var cost = new Cost(amount);
        
        // Assert
        cost.Amount.Should().Be(amount);
        cost.Currency.Should().Be("EUR");
    }
    
    [Fact]
    public void Cost_WithZeroAmount_ShouldCreateInstance()
    {
        // Arrange
        decimal amount = 0m;
        
        // Act
        var cost = new Cost(amount);
        
        // Assert
        cost.Amount.Should().Be(0m);
        cost.Currency.Should().Be("EUR");
    }
    
    [Fact]
    public void Cost_WithNegativeAmount_ShouldThrowArgumentException()
    {
        // Arrange
        decimal amount = -10.50m;
        
        // Act
        Action act = () => new Cost(amount);
        
        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Cost cannot be negative*")
            .And.ParamName.Should().Be("amount");
    }
    
    [Fact]
    public void Cost_ToString_ShouldReturnFormattedStringForSmallAmount()
    {
        // Arrange
        decimal amount = 0.0001m;
        string expectedString = "0.0001 EUR";
        
        // Act
        var cost = new Cost(amount);
        
        // Assert
        cost.ToString().Should().Be(expectedString);
    }
    
    [Fact]
    public void Cost_ToString_ShouldReturnFormattedStringForWholeAmount()
    {
        // Arrange
        decimal amount = 1m;
        string expectedString = "1.0000 EUR";
        
        // Act
        var cost = new Cost(amount);
        
        // Assert
        cost.ToString().Should().Be(expectedString);
    }
    
    [Fact]
    public void Cost_ToString_ShouldReturnFormattedStringForDecimalAmount()
    {
        // Arrange
        decimal amount = 10.5m;
        string expectedString = "10.5000 EUR";
        
        // Act
        var cost = new Cost(amount);
        
        // Assert
        cost.ToString().Should().Be(expectedString);
    }
    
    [Fact]
    public void Cost_ToString_ShouldReturnFormattedStringForPreciseAmount()
    {
        // Arrange
        decimal amount = 999.9999m;
        string expectedString = "999.9999 EUR";
        
        // Act
        var cost = new Cost(amount);
        
        // Assert
        cost.ToString().Should().Be(expectedString);
    }
    
    [Fact]
    public void Cost_WithSameAmount_ShouldBeEqual()
    {
        // Arrange
        var cost1 = new Cost(10.50m);
        var cost2 = new Cost(10.50m);
        
        // Act & Assert
        cost1.Should().Be(cost2);
        (cost1 == cost2).Should().BeTrue();
    }
    
    [Fact]
    public void Cost_WithDifferentAmounts_ShouldNotBeEqual()
    {
        // Arrange
        var cost1 = new Cost(10.50m);
        var cost2 = new Cost(20.50m);
        
        // Act & Assert
        cost1.Should().NotBe(cost2);
        (cost1 == cost2).Should().BeFalse();
    }
    
    [Fact]
    public void Cost_Currency_ShouldAlwaysBeEUR()
    {
        // Arrange
        var costs = new[]
        {
            new Cost(0m),
            new Cost(1m),
            new Cost(100.50m),
            new Cost(999.99m)
        };
        
        // Act & Assert
        foreach (var cost in costs)
        {
            cost.Currency.Should().Be("EUR");
        }
    }
    
    [Fact]
    public void Cost_WithDecimalPrecision_ShouldMaintainPrecision()
    {
        // Arrange
        decimal amount = 10.123456789m;
        
        // Act
        var cost = new Cost(amount);
        
        // Assert
        cost.Amount.Should().Be(amount);
    }
}