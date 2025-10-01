using FluentAssertions;
using LLMGateway.Domain.Entities;
using LLMGateway.Domain.Enums;
using LLMGateway.Domain.ValueObjects;
using Xunit;

namespace LLMGateway.UnitTests.Domain.Entities;

public class RequestLogTests
{
    [Fact]
    public void RequestLog_Create_ShouldInitializeWithPendingStatus()
    {
        // Arrange
        var modelUsed = new ModelName("gpt-4");
        var tokens = new TokenCount(10, 20);
        var estimatedCost = new Cost(0.5m);
        
        // Act
        var requestLog = RequestLog.Create(modelUsed, tokens, estimatedCost);
        
        // Assert
        requestLog.Id.Should().NotBeEmpty();
        requestLog.Timestamp.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        requestLog.ModelUsed.Should().Be(modelUsed);
        requestLog.Tokens.Should().Be(tokens);
        requestLog.EstimatedCost.Should().Be(estimatedCost);
        requestLog.Status.Should().Be(RequestStatus.Pending);
        requestLog.DurationMs.Should().Be(0);
        requestLog.ErrorMessage.Should().BeNull();
        requestLog.TenantId.Should().BeNull();
    }
    
    [Fact]
    public void RequestLog_MarkAsCompleted_ShouldUpdateStatusAndDuration()
    {
        // Arrange
        var requestLog = CreateTestRequestLog();
        int durationMs = 1500;
        
        // Act
        requestLog.MarkAsCompleted(durationMs);
        
        // Assert
        requestLog.Status.Should().Be(RequestStatus.Success);
        requestLog.DurationMs.Should().Be(durationMs);
        requestLog.ErrorMessage.Should().BeNull();
    }
    
    [Fact]
    public void RequestLog_MarkAsFailed_ShouldUpdateStatusDurationAndErrorMessage()
    {
        // Arrange
        var requestLog = CreateTestRequestLog();
        int durationMs = 2000;
        string errorMessage = "API rate limit exceeded";
        
        // Act
        requestLog.MarkAsFailed(errorMessage, durationMs);
        
        // Assert
        requestLog.Status.Should().Be(RequestStatus.Failed);
        requestLog.DurationMs.Should().Be(durationMs);
        requestLog.ErrorMessage.Should().Be(errorMessage);
    }
    
    [Fact]
    public void RequestLog_MarkAsPartialSuccess_ShouldUpdateStatusAndDuration()
    {
        // Arrange
        var requestLog = CreateTestRequestLog();
        int durationMs = 1800;
        string? errorMessage = "Partial response received";
        
        // Act
        requestLog.MarkAsPartialSuccess(durationMs, errorMessage);
        
        // Assert
        requestLog.Status.Should().Be(RequestStatus.PartialSuccess);
        requestLog.DurationMs.Should().Be(durationMs);
        requestLog.ErrorMessage.Should().Be(errorMessage);
    }
    
    [Fact]
    public void RequestLog_MarkAsPartialSuccess_WithoutErrorMessage_ShouldUpdateStatusAndDuration()
    {
        // Arrange
        var requestLog = CreateTestRequestLog();
        int durationMs = 1800;
        
        // Act
        requestLog.MarkAsPartialSuccess(durationMs);
        
        // Assert
        requestLog.Status.Should().Be(RequestStatus.PartialSuccess);
        requestLog.DurationMs.Should().Be(durationMs);
        requestLog.ErrorMessage.Should().BeNull();
    }
    
    [Fact]
    public void RequestLog_StateTransitions_ShouldWorkCorrectly()
    {
        // Arrange
        var requestLog = CreateTestRequestLog();
        
        // Initial state should be Pending
        requestLog.Status.Should().Be(RequestStatus.Pending);
        
        // Mark as completed
        requestLog.MarkAsCompleted(1000);
        requestLog.Status.Should().Be(RequestStatus.Success);
        
        // Try to mark as failed (should still work - business logic allows state changes)
        requestLog.MarkAsFailed("New error", 2000);
        requestLog.Status.Should().Be(RequestStatus.Failed);
        requestLog.ErrorMessage.Should().Be("New error");
        requestLog.DurationMs.Should().Be(2000);
        
        // Mark as partial success
        requestLog.MarkAsPartialSuccess(1500, "Partial issue");
        requestLog.Status.Should().Be(RequestStatus.PartialSuccess);
        requestLog.ErrorMessage.Should().Be("Partial issue");
        requestLog.DurationMs.Should().Be(1500);
    }
    
    [Fact]
    public void RequestLog_Create_WithDifferentParameters_ShouldCreateDifferentInstances()
    {
        // Arrange
        var model1 = new ModelName("gpt-4");
        var model2 = new ModelName("gpt-3.5-turbo");
        var tokens = new TokenCount(10, 20);
        var cost = new Cost(0.5m);
        
        // Act
        var requestLog1 = RequestLog.Create(model1, tokens, cost);
        var requestLog2 = RequestLog.Create(model2, tokens, cost);
        
        // Assert
        requestLog1.Should().NotBe(requestLog2);
        requestLog1.Id.Should().NotBe(requestLog2.Id);
        requestLog1.ModelUsed.Should().Be(model1);
        requestLog2.ModelUsed.Should().Be(model2);
    }
    
    [Fact]
    public void RequestLog_Create_ShouldGenerateUniqueIds()
    {
        // Arrange
        var model = new ModelName("gpt-4");
        var tokens = new TokenCount(10, 20);
        var cost = new Cost(0.5m);
        
        // Act
        var requestLogs = Enumerable.Range(0, 100)
            .Select(_ => RequestLog.Create(model, tokens, cost))
            .ToList();
        
        // Assert
        var uniqueIds = requestLogs.Select(rl => rl.Id).Distinct().ToList();
        uniqueIds.Count.Should().Be(100);
    }
    
    [Fact]
    public void RequestLog_Timestamp_ShouldBeUtc()
    {
        // Arrange & Act
        var requestLog = CreateTestRequestLog();
        
        // Assert
        requestLog.Timestamp.Kind.Should().Be(DateTimeKind.Utc);
    }
    
    private static RequestLog CreateTestRequestLog()
    {
        var modelUsed = new ModelName("gpt-4");
        var tokens = new TokenCount(10, 20);
        var estimatedCost = new Cost(0.5m);
        return RequestLog.Create(modelUsed, tokens, estimatedCost);
    }
}