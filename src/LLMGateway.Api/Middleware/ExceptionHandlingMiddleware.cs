using System.Text.Json;

namespace LLMGateway.Api.Middleware;

/// <summary>
/// Global exception handling middleware
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.Clear();
        context.Response.ContentType = "application/json";
        
        var response = exception switch
        {
            ArgumentException => CreateErrorResponse("Invalid argument", StatusCodes.Status400BadRequest, exception.Message),
            InvalidOperationException => CreateErrorResponse("Invalid operation", StatusCodes.Status400BadRequest, exception.Message),
            UnauthorizedAccessException => CreateErrorResponse("Unauthorized", StatusCodes.Status401Unauthorized, exception.Message),
            KeyNotFoundException => CreateErrorResponse("Resource not found", StatusCodes.Status404NotFound, exception.Message),
            TimeoutException => CreateErrorResponse("Request timeout", StatusCodes.Status408RequestTimeout, exception.Message),
            _ => CreateErrorResponse("Internal server error", StatusCodes.Status500InternalServerError, "An unexpected error occurred")
        };

        context.Response.StatusCode = response.StatusCode;
        
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        var jsonResponse = JsonSerializer.Serialize(response, jsonOptions);
        await context.Response.WriteAsync(jsonResponse);
    }

    private static ErrorResponse CreateErrorResponse(string type, int statusCode, string message)
    {
        return new ErrorResponse
        {
            Type = type,
            StatusCode = statusCode,
            Message = message,
            Timestamp = DateTime.UtcNow
        };
    }
}

/// <summary>
/// Standard error response format
/// </summary>
public class ErrorResponse
{
    public string Type { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}

/// <summary>
/// Extension methods for ExceptionHandlingMiddleware registration
/// </summary>
public static class ExceptionHandlingMiddlewareExtensions
{
    /// <summary>
    /// Adds global exception handling middleware to the pipeline
    /// </summary>
    /// <param name="builder">The application builder</param>
    /// <returns>The application builder for chaining</returns>
    public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}