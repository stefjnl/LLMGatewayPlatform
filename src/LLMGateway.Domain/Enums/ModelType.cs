namespace LLMGateway.Domain.Enums;

/// <summary>
/// Represents the type classification of AI models based on their characteristics.
/// </summary>
public enum ModelType
{
    /// <summary>
    /// Fast models optimized for quick responses with lower quality.
    /// </summary>
    Fast,
    
    /// <summary>
    /// Balanced models offering a trade-off between speed and quality.
    /// </summary>
    Balanced,
    
    /// <summary>
    /// High-quality models optimized for best possible responses.
    /// </summary>
    Quality,
    
    /// <summary>
    /// Models with large context windows for handling extensive input.
    /// </summary>
    LargeContext
}