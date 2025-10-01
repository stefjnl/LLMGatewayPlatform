using LLMGateway.Application.Interfaces;
using LLMGateway.Domain.Entities;
using LLMGateway.Domain.Enums;
using LLMGateway.Domain.ValueObjects;
using LLMGateway.Infrastructure.Persistence;
using LLMGateway.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Testcontainers.PostgreSql;
using Xunit;

namespace LLMGateway.IntegrationTests.Persistence.Repositories;

/// <summary>
/// Integration tests for the RequestLogRepository using Testcontainers.
/// </summary>
public class RequestLogRepositoryTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgresContainer;
    private GatewayDbContext _dbContext = null!;
    private IRequestLogRepository _repository = null!;

    public RequestLogRepositoryTests()
    {
        _postgresContainer = new PostgreSqlBuilder()
            .WithImage("postgres:15")
            .WithDatabase("testdb")
            .WithUsername("testuser")
            .WithPassword("testpass")
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _postgresContainer.StartAsync();
        
        var options = new DbContextOptionsBuilder<GatewayDbContext>()
            .UseNpgsql(_postgresContainer.GetConnectionString())
            .Options;

        _dbContext = new GatewayDbContext(options);
        await _dbContext.Database.EnsureCreatedAsync();

        var loggerMock = new Mock<ILogger<RequestLogRepository>>();
        _repository = new RequestLogRepository(_dbContext, loggerMock.Object);
    }

    public async Task DisposeAsync()
    {
        await _dbContext.DisposeAsync();
        await _postgresContainer.DisposeAsync();
    }

    [Fact]
    public async Task AddAsync_WithValidRequestLog_ShouldPersistToDatabase()
    {
        // Arrange
        var requestLog = RequestLog.Create(
            new ModelName("test-model"),
            new TokenCount(10, 5),
            new Cost(0.001m));

        // Act
        await _repository.AddAsync(requestLog);
        await _repository.SaveChangesAsync();

        // Assert
        var savedRequestLog = await _dbContext.RequestLogs
            .FirstOrDefaultAsync(rl => rl.Id == requestLog.Id);

        Assert.NotNull(savedRequestLog);
        Assert.Equal("test-model", savedRequestLog.ModelUsed.Value);
        Assert.Equal(10, savedRequestLog.Tokens.PromptTokens);
        Assert.Equal(5, savedRequestLog.Tokens.CompletionTokens);
        Assert.Equal(0.001m, savedRequestLog.EstimatedCost.Amount);
        Assert.Equal(RequestStatus.Pending, savedRequestLog.Status);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ShouldReturnRequestLog()
    {
        // Arrange
        var requestLog = RequestLog.Create(
            new ModelName("test-model"),
            new TokenCount(10, 5),
            new Cost(0.001m));

        await _repository.AddAsync(requestLog);
        await _repository.SaveChangesAsync();

        // Act
        var retrievedRequestLog = await _repository.GetByIdAsync(requestLog.Id);

        // Assert
        Assert.NotNull(retrievedRequestLog);
        Assert.Equal(requestLog.Id, retrievedRequestLog.Id);
        Assert.Equal("test-model", retrievedRequestLog.ModelUsed.Value);
        Assert.Equal(RequestStatus.Pending, retrievedRequestLog.Status);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ShouldReturnNull()
    {
        // Arrange
        var nonExistingId = Guid.NewGuid();

        // Act
        var result = await _repository.GetByIdAsync(nonExistingId);

        // Assert
        Assert.Null(result);
    }
}