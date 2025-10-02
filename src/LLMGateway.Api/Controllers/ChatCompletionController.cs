using LLMGateway.Application.Commands.SendChatCompletion;
using LLMGateway.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using FluentValidation.Results;

namespace LLMGateway.Api.Controllers;

/// <summary>
/// Controller for handling chat completion requests
/// </summary>
[ApiController]
[Route("v1")]
public class ChatCompletionController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ChatCompletionController> _logger;
    private readonly IValidator<ChatCompletionRequest> _requestValidator;

    /// <summary>
    /// Initializes a new instance of the ChatCompletionController
    /// </summary>
    /// <param name="mediator">The mediator instance for sending commands</param>
    /// <param name="logger">The logger instance</param>
    /// <param name="requestValidator">The request validator</param>
    public ChatCompletionController(
        IMediator mediator,
        ILogger<ChatCompletionController> logger,
        IValidator<ChatCompletionRequest> requestValidator)
    {
        _mediator = mediator;
        _logger = logger;
        _requestValidator = requestValidator;
    }

    /// <summary>
    /// Send chat completion request to LLM provider
    /// </summary>
    /// <param name="request">Chat completion request with messages and optional parameters</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Chat completion response with model output</returns>
    [HttpPost("chat/completions")]
    [ProducesResponseType(typeof(ChatCompletionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ChatCompletionResponse>> SendChatCompletion(
        [FromBody] ChatCompletionRequest request,
        CancellationToken cancellationToken)
    {
        var messageCount = request.Messages?.Count() ?? 0;
        _logger.LogInformation("Received chat completion request with {MessageCount} messages",
            messageCount);

        // Manual validation since auto-validation is not configured
        ValidationResult validationResult = await _requestValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var problemDetails = new ValidationProblemDetails
            {
                Title = "Validation Error",
                Status = StatusCodes.Status400BadRequest,
                Detail = "One or more validation errors occurred."
            };

            foreach (var error in validationResult.Errors)
            {
                problemDetails.Errors.Add(error.PropertyName, new[] { error.ErrorMessage });
            }

            return BadRequest(problemDetails);
        }

        var command = new SendChatCompletionCommand(request);
        var response = await _mediator.Send(command, cancellationToken);
        
        return Ok(response);
    }
}