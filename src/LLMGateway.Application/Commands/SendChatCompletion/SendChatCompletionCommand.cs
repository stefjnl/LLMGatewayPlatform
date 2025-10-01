using LLMGateway.Application.DTOs;
using MediatR;

namespace LLMGateway.Application.Commands.SendChatCompletion;

/// <summary>
/// Represents a command to send a chat completion request using CQRS pattern.
/// </summary>
/// <param name="Request">The chat completion request to process.</param>
public record SendChatCompletionCommand(ChatCompletionRequest Request) 
    : IRequest<ChatCompletionResponse>;