using LLMGateway.Application.DTOs;
using LLMGateway.Application.Validators;
using FluentValidation.TestHelper;

namespace LLMGateway.UnitTests.Application.Validators;

/// <summary>
/// Unit tests for ChatCompletionRequestValidator.
/// </summary>
public class ChatCompletionRequestValidatorTests
{
    private readonly ChatCompletionRequestValidator _validator;

    public ChatCompletionRequestValidatorTests()
    {
        _validator = new ChatCompletionRequestValidator();
    }

    [Fact]
    public void Validate_WithNullModel_ShouldNotHaveError()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Model = null,
            Messages = new[] { new Message { Role = "user", Content = "Hello" } }
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveValidationErrorFor(x => x.Model);
    }

    [Fact]
    public void Validate_WithEmptyModel_ShouldNotHaveError()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Model = "",
            Messages = new[] { new Message { Role = "user", Content = "Hello" } }
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveValidationErrorFor(x => x.Model);
    }

    [Fact]
    public void Validate_WithWhitespaceOnlyModel_ShouldHaveError()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Model = "   ",
            Messages = new[] { new Message { Role = "user", Content = "Hello" } }
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Model)
            .WithErrorMessage("Model cannot be whitespace only");
    }

    [Fact]
    public void Validate_WithEmptyMessages_ShouldHaveError()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Model = "gpt-3.5-turbo",
            Messages = Array.Empty<Message>()
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Messages)
            .WithErrorMessage("Messages cannot be empty");
    }

    [Fact]
    public void Validate_WithMessageHavingEmptyRole_ShouldHaveError()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Model = "gpt-3.5-turbo",
            Messages = new[] { new Message { Role = "", Content = "Hello" } }
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Messages)
            .WithErrorMessage("All messages must have a role");
    }

    [Fact]
    public void Validate_WithMessageHavingWhitespaceRole_ShouldHaveError()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Model = "gpt-3.5-turbo",
            Messages = new[] { new Message { Role = "   ", Content = "Hello" } }
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Messages)
            .WithErrorMessage("All messages must have a role");
    }

    [Fact]
    public void Validate_WithMessageHavingNullContent_ShouldHaveError()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Model = "gpt-3.5-turbo",
            Messages = new[] { new Message { Role = "user", Content = null! } }
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Messages)
            .WithErrorMessage("All messages must have content");
    }

    [Fact]
    public void Validate_WithNegativeMaxTokens_ShouldHaveError()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Model = "gpt-3.5-turbo",
            Messages = new[] { new Message { Role = "user", Content = "Hello" } },
            MaxTokens = -1
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.MaxTokens)
            .WithErrorMessage("MaxTokens must be greater than 0");
    }

    [Fact]
    public void Validate_WithTemperatureBelowZero_ShouldHaveError()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Model = "gpt-3.5-turbo",
            Messages = new[] { new Message { Role = "user", Content = "Hello" } },
            Temperature = -0.1
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Temperature)
            .WithErrorMessage("Temperature must be between 0 and 2");
    }

    [Fact]
    public void Validate_WithTemperatureAboveTwo_ShouldHaveError()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Model = "gpt-3.5-turbo",
            Messages = new[] { new Message { Role = "user", Content = "Hello" } },
            Temperature = 2.1
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Temperature)
            .WithErrorMessage("Temperature must be between 0 and 2");
    }

    [Fact]
    public void Validate_WithTopPBelowZero_ShouldHaveError()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Model = "gpt-3.5-turbo",
            Messages = new[] { new Message { Role = "user", Content = "Hello" } },
            TopP = -0.1
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.TopP)
            .WithErrorMessage("TopP must be between 0 and 1");
    }

    [Fact]
    public void Validate_WithTopPAboveOne_ShouldHaveError()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Model = "gpt-3.5-turbo",
            Messages = new[] { new Message { Role = "user", Content = "Hello" } },
            TopP = 1.1
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.TopP)
            .WithErrorMessage("TopP must be between 0 and 1");
    }

    [Fact]
    public void Validate_WithStreamEnabled_ShouldHaveError()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Model = "gpt-3.5-turbo",
            Messages = new[] { new Message { Role = "user", Content = "Hello" } },
            Stream = true
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Stream)
            .WithErrorMessage("Streaming is not supported in MVP");
    }

    [Fact]
    public void Validate_WithValidRequest_ShouldNotHaveAnyErrors()
    {
        // Arrange
        var request = new ChatCompletionRequest
        {
            Model = "gpt-3.5-turbo",
            Messages = new[] { new Message { Role = "user", Content = "Hello" } },
            MaxTokens = 100,
            Temperature = 0.7,
            TopP = 0.9,
            Stream = false
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }
}