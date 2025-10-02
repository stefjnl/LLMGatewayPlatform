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
    private readonly IOptions<ApiKeyAuthOptions> _options;
    private readonly ILogger<ApiKeyAuthMiddleware> _logger;

    public ApiKeyAuthMiddleware(
        RequestDelegate next,
        IOptions<ApiKeyAuthOptions> options,
        ILogger<ApiKeyAuthMiddleware> logger)
    {
        _next = next;
        _options = options;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip authentication for health endpoint and Swagger
        if (context.Request.Path.StartsWithSegments("/health") ||
            context.Request.Path.StartsWithSegments("/swagger") ||
            context.Request.Path.StartsWithSegments("/index.html"))
        {
            await _next(context);
            return;
        }

        var headerName = _options.Value.HeaderName;
        if (!context.Request.Headers.TryGetValue(headerName, out var apiKey))
        {
            _logger.LogWarning("Request rejected - missing API key");
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "API key required",
                detail = $"Include {headerName} header in your request"
            });
            return;
        }

        var validKey = _options.Value.ApiKey;
        if (apiKey != validKey)
        {
            _logger.LogWarning("Request rejected - invalid API key");
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Invalid API key"
            });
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