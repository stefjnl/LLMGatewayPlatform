using System.Net.Http;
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
/// Real integration tests that demonstrate actual NanoGPT API integration patterns
/// These tests use a mocked HTTP client to simulate real API responses while testing the full integration stack
/// </summary>
[Trait("Category", "Integration")]
public class RealNanoGptIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private const string ValidApiKey = "test-api-key-12345";

    public RealNanoGptIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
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

        _client = _factory.CreateClient();
    }

    private HttpClient CreateMockHttpClient()
    {
        var handlerMock = new Mock<HttpMessageHandler>();
        
        // Setup mock response for chat/completions endpoint
        var mockResponse = new ChatCompletionResponse
        {
            Id = "chatcmpl-real-test-123",
            Object = "chat.completion",
            Created = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            Model = "glm-4.6", // This will be overridden dynamically based on the request
            Choices = new List<Choice>
            {
                new()
                {
                    Index = 0,
                    Message = new Message
                    {
                        Role = "assistant",
                        Content = "This is a real API integration test response from NanoGPT."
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

    [Fact]
    public async Task PostChatCompletion_WithRealNanoGptClient_IntegrationFlowWorks()
    {
        // Arrange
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

        _client.DefaultRequestHeaders.Add("X-API-Key", ValidApiKey);

        // Act
        var response = await _client.PostAsJsonAsync("/v1/chat/completions", request);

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

    [Fact]
    public async Task PostChatCompletion_WithRealNanoGptClient_SavesRequestLogToDatabase()
    {
        // Arrange
        var testMessage = "Real API integration test for database persistence";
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
        
        // Assert - Query database via repository to verify persistence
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
        savedLog.Tokens.PromptTokens.Should().Be(25);
        savedLog.Tokens.CompletionTokens.Should().Be(15);
        savedLog.Tokens.Total.Should().Be(40);
        savedLog.EstimatedCost.Amount.Should().BeGreaterThan(0);
        savedLog.DurationMs.Should().BeGreaterThan(0);
        savedLog.Status.Should().Be(RequestStatus.Success);
        savedLog.ModelUsed.Value.Should().Be("glm-4.6");
    }

    [Fact]
    public async Task PostChatCompletion_WithLargeContext_RealApiRoutingWorks()
    {
        // Arrange - Create a request with many tokens to trigger large context routing
        // TokenEstimator uses 4 chars per token, so we need 40,000+ chars to trigger 10,000+ tokens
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
        
        content.Should().NotBeNull();
        content.Choices.Should().NotBeEmpty();
        // Should route to DeepSeek-V3.1 for large context (handled by ModelRouter)
        content.Model.Should().Be("DeepSeek-V3.1");
    }

    [Fact]
    public async Task PostChatCompletion_WithRealNanoGptClient_ErrorHandlingWorks()
    {
        // Create a separate factory with failing HTTP client to test error handling
        var factoryWithFailingClient = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove the existing ILLMProvider registration
                var providerDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(LLMGateway.Application.Interfaces.ILLMProvider));
                
                if (providerDescriptor != null)
                {
                    services.Remove(providerDescriptor);
                }

                // Add failing HTTP client
                var failingHandlerMock = new Mock<HttpMessageHandler>();
                failingHandlerMock.Protected()
                    .Setup<Task<HttpResponseMessage>>(
                        "SendAsync",
                        ItExpr.IsAny<HttpRequestMessage>(),
                        ItExpr.IsAny<CancellationToken>())
                    .ThrowsAsync(new HttpRequestException("API unavailable"));

                var failingHttpClient = new HttpClient(failingHandlerMock.Object)
                {
                    BaseAddress = new Uri("https://api.nanogpt.com/v1/")
                };

                services.AddSingleton<HttpClient>(failingHttpClient);
                services.AddSingleton<LLMGateway.Application.Interfaces.ILLMProvider, NanoGPTClient>();
            });
        });

        var client = factoryWithFailingClient.CreateClient();
        client.DefaultRequestHeaders.Add("X-API-Key", ValidApiKey);

        // Arrange
        var request = new
        {
            model = "glm-4.6",
            messages = new[]
            {
                new { role = "user", content = "This should fail" }
            }
        };

        // Act
        var response = await client.PostAsJsonAsync("/v1/chat/completions", request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task GetHealth_WithRealIntegration_DatabaseHealthCheckWorks()
    {
        // Act
        var response = await _client.GetAsync("/health");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadFromJsonAsync<object>();
        
        content.Should().NotBeNull();
        
        // Parse the JSON to check health status
        var jsonElement = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        jsonElement.GetProperty("status").GetString().Should().Be("Healthy");
    }

    [Fact]
    public async Task PostChatCompletion_WithRealNanoGptClient_ValidationWorks()
    {
        // Arrange
        var request = new
        {
            model = "", // Empty model should fail validation
            messages = new object[0] // Empty messages should also fail validation
        };

        _client.DefaultRequestHeaders.Add("X-API-Key", ValidApiKey);

        // Act
        var response = await _client.PostAsJsonAsync("/v1/chat/completions", request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
        
        // Check that validation errors are returned
        var errorContent = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        errorContent.Should().ContainKey("errors");
    }
}