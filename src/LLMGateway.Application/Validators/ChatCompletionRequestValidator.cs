using LLMGateway.Application.DTOs;
using FluentValidation;

namespace LLMGateway.Application.Validators;

/// <summary>
/// Validates ChatCompletionRequest using FluentValidation rules.
/// </summary>
public class ChatCompletionRequestValidator : AbstractValidator<ChatCompletionRequest>
{
    public ChatCompletionRequestValidator()
    {
        RuleFor(x => x.Model)
            .Must(model => string.IsNullOrEmpty(model) || !string.IsNullOrWhiteSpace(model))
            .WithMessage("Model cannot be whitespace only");

        RuleFor(x => x.Messages)
            .NotEmpty()
            .WithMessage("Messages cannot be empty");

        RuleFor(x => x.Messages)
            .Must(messages => messages.All(m => !string.IsNullOrWhiteSpace(m.Role)))
            .WithMessage("All messages must have a role");

        RuleFor(x => x.Messages)
            .Must(messages => messages.All(m => m.Content != null))
            .WithMessage("All messages must have content");

        RuleFor(x => x.MaxTokens)
            .GreaterThan(0)
            .When(x => x.MaxTokens.HasValue)
            .WithMessage("MaxTokens must be greater than 0");

        RuleFor(x => x.Temperature)
            .InclusiveBetween(0.0, 2.0)
            .When(x => x.Temperature.HasValue)
            .WithMessage("Temperature must be between 0 and 2");

        RuleFor(x => x.TopP)
            .InclusiveBetween(0.0, 1.0)
            .When(x => x.TopP.HasValue)
            .WithMessage("TopP must be between 0 and 1");

        RuleFor(x => x.Stream)
            .Equal(false)
            .When(x => x.Stream.HasValue)
            .WithMessage("Streaming is not supported in MVP");
    }
}