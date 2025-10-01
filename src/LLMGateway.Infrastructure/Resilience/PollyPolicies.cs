using Microsoft.Extensions.Logging;
using Polly;
using Polly.Extensions.Http;

namespace LLMGateway.Infrastructure.Resilience;

/// <summary>
/// Provides Polly resilience policies for HTTP client operations.
/// </summary>
public static class PollyPolicies
{
    /// <summary>
    /// Gets a retry policy for handling transient HTTP errors.
    /// </summary>
    /// <param name="logger">The logger instance for logging retry attempts.</param>
    /// <returns>A retry policy that handles transient HTTP errors.</returns>
    public static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy(ILogger logger)
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .Or<TimeoutException>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryAttempt, context) =>
                {
                    logger.LogWarning(
                        "Retry {RetryAttempt} after {Delay}s due to {Error}",
                        retryAttempt, timespan.TotalSeconds, outcome.Exception?.Message ?? outcome.Result?.StatusCode.ToString());
                });
    }

    /// <summary>
    /// Gets a timeout policy for HTTP requests.
    /// </summary>
    /// <param name="timeoutSeconds">The timeout duration in seconds.</param>
    /// <returns>A timeout policy for HTTP requests.</returns>
    public static IAsyncPolicy<HttpResponseMessage> GetTimeoutPolicy(int timeoutSeconds)
    {
        return Policy.TimeoutAsync<HttpResponseMessage>(timeoutSeconds);
    }
}