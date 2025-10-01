using LLMGateway.Application.DTOs;
using LLMGateway.Application.Interfaces;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text.Json;

namespace LLMGateway.Infrastructure.Providers;

/// <summary>
/// Implementation of the LLM provider for NanoGPT API integration.
/// </summary>
public class NanoGPTClient : ILLMProvider
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<NanoGPTClient> _logger;

    /// <summary>
    /// Initializes a new instance of the NanoGPTClient class.
    /// </summary>
    /// <param name="httpClient">The HTTP client for making API requests.</param>
    /// <param name="logger">The logger instance.</param>
    public NanoGPTClient(HttpClient httpClient, ILogger<NanoGPTClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <summary>
    /// Sends a chat completion request to the NanoGPT API.
    /// </summary>
    /// <param name="request">The chat completion request to send.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The chat completion response from the provider.</returns>
    public async Task<ChatCompletionResponse> SendChatCompletionAsync(
        ChatCompletionRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Sending chat completion request to NanoGPT: Model={Model}, Messages={MessageCount}",
            request.Model, request.Messages.Count());

        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                "chat/completions",
                request,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ChatCompletionResponse>(
                cancellationToken: cancellationToken);

            if (result == null)
                throw new InvalidOperationException("NanoGPT returned null response");

            _logger.LogInformation(
                "NanoGPT response received: Id={Id}, Model={Model}, Tokens={Tokens}",
                result.Id, result.Model, result.Usage?.TotalTokens ?? 0);

            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error calling NanoGPT API");
            throw;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON deserialization error from NanoGPT API");
            throw;
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogWarning(ex, "NanoGPT API request was cancelled");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error calling NanoGPT API");
            throw;
        }
    }
}