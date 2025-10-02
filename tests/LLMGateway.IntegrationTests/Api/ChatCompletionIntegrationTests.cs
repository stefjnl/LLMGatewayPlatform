using System.Net.Http.Json;
using System.Text.Json;
using LLMGateway.Application.DTOs;
using LLMGateway.Domain.Entities;
using LLMGateway.Domain.Enums;
using LLMGateway.Infrastructure.Persistence;
using LLMGateway.Infrastructure.Providers;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;
using FluentAssertions;
using Moq;
using Moq.Protected;

namespace LLMGateway.IntegrationTests.Api;

/// <summary>
/// Consolidated integration tests for ChatCompletion API endpoints with trait-based categorization
/// </summary>
public class ChatCompletionIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private const string ValidApiKey = "dev-test-key-12345";

    public ChatCompletionIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Trait("Category", "Unit")]
    [Fact]
    public async Task ChatCompletion_WithValidRequest_ReturnsSuccessResponse()
    {
        // Arrange
        var request = new
        {
            model = "gpt-3.5-turbo",
            messages = new[]
            {
                new { role = "user", content = "Hello, how are you?" }
            },
            temperature = 0.7,
            max_tokens = 100
        };

        _client.DefaultRequestHeaders.Add("X-API-Key", ValidApiKey);

        // Act
        var response = await _client.PostAsJsonAsync("/v1/chat/completions", request);

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadFromJsonAsync<ChatCompletionResponse>();
        
        Assert.NotNull(content);
        Assert.NotNull(content.Choices);
        Assert.NotEmpty(content.Choices);
        
        var firstChoice = content.Choices.First();
        Assert.Equal("assistant", firstChoice.Message.Role);
        Assert.NotNull(firstChoice.Message.Content);
        Assert.True(content.Usage.TotalTokens > 0);
    }

    [Trait("Category", "Unit")]
    [Fact]
    public async Task ChatCompletion_WithoutApiKey_ReturnsUnauthorized()
    {
        // Arrange
        var request = new
        {
            model = "gpt-3.5-turbo",
            messages = new[]
            {
                new { role = "user", content = "Hello" }
            }
        };

        // Act
        var response = await _client.PostAsJsonAsync("/v1/chat/completions", request);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
        
        var errorContent = await response.Content.ReadFromJsonAsync<object>();
        Assert.NotNull(errorContent);
    }

    [Trait("Category", "Unit")]
    [Fact]
    public async Task ChatCompletion_WithInvalidApiKey_ReturnsUnauthorized()
    {
        // Arrange
        var request = new
        {
            model = "gpt-3.5-turbo",
            messages = new[]
            {
                new { role = "user", content = "Hello" }
            }
        };

        _client.DefaultRequestHeaders.Add("X-API-Key", "invalid-key");

        // Act
        var response = await _client.PostAsJsonAsync("/v1/chat/completions", request);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Trait("Category", "Unit")]
    [Fact]
    public async Task ChatCompletion_WithEmptyMessages_ReturnsValidationError()
    {
        // Arrange
        var request = new
        {
            model = "gpt-3.5-turbo",
            messages = new object[0] // Empty messages array
        };

        _client.DefaultRequestHeaders.Add("X-API-Key", ValidApiKey);

        // Act
        var response = await _client.PostAsJsonAsync("/v1/chat/completions", request);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        
        var errorContent = await response.Content.ReadFromJsonAsync<object>();
        Assert.NotNull(errorContent);
    }

    [Trait("Category", "Unit")]
    [Fact]
    public async Task ChatCompletion_WithWhitespaceOnlyModel_ReturnsValidationError()
    {
        // Arrange
        var request = new
        {
            model = "   ", // Whitespace-only model name
            messages = new[]
            {
                new { role = "user", content = "Hello" }
            }
        };

        _client.DefaultRequestHeaders.Add("X-API-Key", ValidApiKey);

        // Act
        var response = await _client.PostAsJsonAsync("/v1/chat/completions", request);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Trait("Category", "Unit")]
    [Fact]
    public async Task HealthEndpoint_ReturnsHealthyStatus()
    {
        // Act
        var response = await _client.GetAsync("/health");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadFromJsonAsync<object>();
        
        Assert.NotNull(content);
        
        // Parse the JSON to check health status
        var jsonElement = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        Assert.Equal("Healthy", jsonElement.GetProperty("status").GetString());
    }

    [Trait("Category", "Unit")]
    [Fact]
    public async Task HealthEndpoint_WithoutApiKey_ReturnsSuccess()
    {
        // Act - Health endpoint should not require API key
        var response = await _client.GetAsync("/health");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Trait("Category", "Unit")]
    [Fact]
    public async Task SwaggerEndpoint_ReturnsSuccess()
    {
        // Act - Swagger endpoint should not require API key
        var response = await _client.GetAsync("/swagger/v1/swagger.json");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("LLM Gateway API", content);
    }

    [Trait("Category", "Integration")]
    [Fact]
    public async Task ChatCompletion_WithLargeContext_RoutesToLargeContextModel()
    {
        // Arrange - Create a request with many tokens to trigger large context routing
        var largeContent = new string('a', 45000); // Large content to trigger DeepSeek-V3.1 routing
        var request = new
        {
            // No model specified - will trigger auto-routing based on content size
            messages = new[]
            {
                new { role = "user", content = largeContent }
            },
            temperature = 0.7,
            max_tokens = 100
        };

        _client.DefaultRequestHeaders.Add("X-API-Key", ValidApiKey);

        // Act
        var response = await _client.PostAsJsonAsync("/v1/chat/completions", request);

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadFromJsonAsync<ChatCompletionResponse>();
        
        Assert.NotNull(content);
        Assert.NotNull(content.Choices);
        Assert.NotEmpty(content.Choices);
        // Should route to DeepSeek-V3.1 for large context (handled by ModelRouter)
        content.Model.Should().Be("DeepSeek-V3.1");
    }

    [Trait("Category", "Integration")]
    [Fact]
    public async Task ChatCompletion_SavesRequestLogToDatabase()
    {
        // Arrange
        var testMessage = "Test message for database persistence verification";
        var request = new
        {
            model = "glm-4.6",
            messages = new[]
            {
                new { role = "user", content = testMessage }
            },
            temperature = 0.7,
            max_tokens = 50
        };
        
        _client.DefaultRequestHeaders.Add("X-API-Key", ValidApiKey);

        // Act
        var response = await _client.PostAsJsonAsync("/v1/chat/completions", request);
        var result = await response.Content.ReadFromJsonAsync<ChatCompletionResponse>();
        
        // Assert - Query database via repository
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GatewayDbContext>();
        
        // Wait a moment for async processing to complete
        await Task.Delay(1000);
        
        var logs = await dbContext.RequestLogs
            .Where(log => log.ModelUsed.Value == result!.Model)
            .OrderByDescending(log => log.Timestamp)
            .Take(1)
            .ToListAsync();
        
        logs.Should().NotBeEmpty();
        var savedLog = logs[0];
        savedLog.Tokens.PromptTokens.Should().BeGreaterThan(0);
        savedLog.Tokens.CompletionTokens.Should().BeGreaterThan(0);
        savedLog.EstimatedCost.Amount.Should().BeGreaterThan(0);
        savedLog.DurationMs.Should().BeGreaterThan(0);
        savedLog.Status.Should().Be(RequestStatus.Success);
    }

    [Trait("Category", "Integration")]
    [Fact]
    public async Task GetHealth_WithPostgreSQLDown_ReturnsUnhealthy()
    {
        // Create a separate factory with PostgreSQL connection to non-existent server
        var factoryWithPostgresDown = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((context, config) =>
            {
                // Override with PostgreSQL connection to non-existent server
                config.AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["ConnectionStrings:DefaultConnection"] = "Host=non-existent-postgres-server.local;Database=llmgateway_test;Port=5432;User Id=testuser;Password=testpass;Timeout=5;"
                });
            });

            builder.ConfigureServices(services =>
            {
                // Remove the existing DbContext registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<GatewayDbContext>));
                
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add DbContext with PostgreSQL connection to non-existent server
                services.AddDbContext<GatewayDbContext>(options =>
                {
                    options.UseNpgsql("Host=non-existent-postgres-server.local;Database=llmgateway_test;Port=5432;User Id=testuser;Password=testpass;Timeout=5;");
                });
            });
        });

        var client = factoryWithPostgresDown.CreateClient();

        // Act
        var response = await client.GetAsync("/health");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.ServiceUnavailable);
        
        var jsonElement = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        jsonElement.GetProperty("status").GetString().Should().Be("Unhealthy");
    }

    [Trait("Category", "Integration")]
    [Fact]
    public async Task PostChatCompletion_WithRealNanoGptClient_IntegrationFlowWorks()
    {
        // Create a factory with mocked HTTP client for real NanoGPT integration testing
        var factoryWithMockedHttp = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((context, config) =>
            {
                // Override with test configuration
                config.AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["ApiKeyAuth:ApiKey"] = "test-api-key-12345",
                    ["ApiKeyAuth:HeaderName"] = "X-API-Key",
                    ["NanoGPT:BaseUrl"] = "https://api.nanogpt.com/v1",
                    ["NanoGPT:ApiKey"] = "real-nanogpt-api-key",
                    ["NanoGPT:Timeout"] = "00:00:30"
                });
            });

            builder.ConfigureServices(services =>
            {
                // Remove the existing DbContext registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<GatewayDbContext>));
                
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add in-memory test database for reliable testing
                services.AddDbContext<GatewayDbContext>(options =>
                {
                    options.UseInMemoryDatabase("LLMGateway_RealApi_Test");
                });

                // Replace ILLMProvider with real NanoGPTClient but with mocked HTTP client
                var providerDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(LLMGateway.Application.Interfaces.ILLMProvider));
                
                if (providerDescriptor != null)
                {
                    services.Remove(providerDescriptor);
                }

                // Add mocked HTTP client for NanoGPT
                var httpClientMock = CreateMockHttpClient();
                services.AddSingleton<HttpClient>(httpClientMock);
                services.AddSingleton<LLMGateway.Application.Interfaces.ILLMProvider, NanoGPTClient>();
            });
        });

        var client = factoryWithMockedHttp.CreateClient();
        
        var request = new
        {
            model = "glm-4.6",
            messages = new[]
            {
                new { role = "user", content = "Hello, this is a real integration test." }
            },
            temperature = 0.7,
            max_tokens = 100
        };

        client.DefaultRequestHeaders.Add("X-API-Key", "test-api-key-12345");

        // Act
        var response = await client.PostAsJsonAsync("/v1/chat/completions", request);

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadFromJsonAsync<ChatCompletionResponse>();
        
        content.Should().NotBeNull();
        content.Choices.Should().NotBeEmpty();
        content.Model.Should().Be("glm-4.6");
        content.Id.Should().Be("chatcmpl-real-test-123");
        
        var firstChoice = content.Choices.First();
        firstChoice.Message.Role.Should().Be("assistant");
        firstChoice.Message.Content.Should().Contain("real API integration test");
        content.Usage.TotalTokens.Should().Be(40);
    }

    private HttpClient CreateMockHttpClient()
    {
        var handlerMock = new Mock<HttpMessageHandler>();
        
        // Setup mock response for chat/completions endpoint
        handlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync((HttpRequestMessage request, CancellationToken cancellationToken) =>
            {
                // Read the request content to determine the model
                var requestContent = request.Content.ReadFromJsonAsync<ChatCompletionRequest>().Result;
                var responseModel = requestContent?.Model ?? "glm-4.6";
                
                // Create dynamic response based on the requested model
                var dynamicResponse = new ChatCompletionResponse
                {
                    Id = "chatcmpl-real-test-123",
                    Object = "chat.completion",
                    Created = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                    Model = responseModel,
                    Choices = new List<Choice>
                    {
                        new()
                        {
                            Index = 0,
                            Message = new Message
                            {
                                Role = "assistant",
                                Content = $"This is a real API integration test response from NanoGPT for model {responseModel}."
                            },
                            FinishReason = "stop"
                        }
                    },
                    Usage = new Usage
                    {
                        PromptTokens = 25,
                        CompletionTokens = 15,
                        TotalTokens = 40
                    }
                };

                return new HttpResponseMessage
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Content = JsonContent.Create(dynamicResponse)
                };
            })
            .Verifiable();

        return new HttpClient(handlerMock.Object)
        {
            BaseAddress = new Uri("https://api.nanogpt.com/v1/")
        };
    }
}