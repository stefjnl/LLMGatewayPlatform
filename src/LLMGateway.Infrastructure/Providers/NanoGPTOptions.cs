namespace LLMGateway.Infrastructure.Providers;

/// <summary>
/// Configuration options for NanoGPT API integration.
/// </summary>
public class NanoGPTOptions
{
    /// <summary>
    /// Gets the configuration section name for NanoGPT settings.
    /// </summary>
    public const string SectionName = "NanoGPT";

    /// <summary>
    /// Gets or sets the API key for NanoGPT authentication.
    /// </summary>
    public required string ApiKey { get; init; }

    /// <summary>
    /// Gets or sets the base URL for the NanoGPT API.
    /// </summary>
    public required string BaseUrl { get; init; }

    /// <summary>
    /// Gets or sets the timeout in seconds for API requests.
    /// </summary>
    public int TimeoutSeconds { get; init; } = 60;
}