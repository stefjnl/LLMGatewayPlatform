using System.Net.Http.Json;
using System.Text.Json;
using LLMGateway.Application.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using FluentAssertions;

namespace LLMGateway.IntegrationTests.Api;

/// <summary>
/// Integration tests for ChatCompletion API endpoints
/// </summary>
public class ChatCompletionEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private const string ValidApiKey = "dev-test-key-12345";

    public ChatCompletionEndpointTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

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
            }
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

    [Fact]
    public async Task HealthEndpoint_WithoutApiKey_ReturnsSuccess()
    {
        // Act - Health endpoint should not require API key
        var response = await _client.GetAsync("/health");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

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
}