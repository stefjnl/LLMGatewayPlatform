using Microsoft.Extensions.Options;

namespace LLMGateway.Api.Middleware;

/// <summary>
/// Configuration for API Key authentication
/// </summary>
public class ApiKeyAuthOptions
{
    public const string SectionName = "ApiKeyAuth";
    public string ApiKey { get; set; } = string.Empty;
    public string HeaderName { get; set; } = "X-API-Key";
}

/// <summary>
/// Middleware for API Key authentication
/// </summary>
public class ApiKeyAuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiKeyAuthMiddleware> _logger;
    private readonly string _apiKey;
    private readonly string _headerName;

    public ApiKeyAuthMiddleware(
        RequestDelegate next,
        ILogger<ApiKeyAuthMiddleware> logger,
        IOptions<ApiKeyAuthOptions> options)
    {
        _next = next;
        _logger = logger;
        _apiKey = options.Value.ApiKey;
        _headerName = options.Value.HeaderName;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip API key validation for health checks and Swagger
        if (context.Request.Path.StartsWithSegments("/health") || 
            context.Request.Path.StartsWithSegments("/swagger"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(_headerName, out var extractedApiKey))
        {
            _logger.LogWarning("API Key header '{HeaderName}' not found", _headerName);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("API Key is missing");
            return;
        }

        if (!string.Equals(extractedApiKey, _apiKey, StringComparison.Ordinal))
        {
            _logger.LogWarning("Invalid API Key provided");
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Invalid API Key");
            return;
        }

        await _next(context);
    }
}

/// <summary>
/// Extension methods for ApiKeyAuthMiddleware registration
/// </summary>
public static class ApiKeyAuthMiddlewareExtensions
{
    /// <summary>
    /// Adds API Key authentication middleware to the pipeline
    /// </summary>
    /// <param name="builder">The application builder</param>
    /// <returns>The application builder for chaining</returns>
    public static IApplicationBuilder UseApiKeyAuth(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ApiKeyAuthMiddleware>();
    }
}