using LLMGateway.Application.DTOs;

namespace LLMGateway.Application.Interfaces;

/// <summary>
/// Defines the contract for LLM provider client abstraction using NanoGPT-compliant DTOs.
/// </summary>
public interface ILLMProvider
{
    /// <summary>
    /// Sends a chat completion request to the LLM provider.
    /// </summary>
    /// <param name="request">The chat completion request to send.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The chat completion response from the provider.</returns>
    Task<ChatCompletionResponse> SendChatCompletionAsync(ChatCompletionRequest request, CancellationToken cancellationToken);
}