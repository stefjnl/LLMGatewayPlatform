namespace LLMGateway.Domain.ValueObjects;

/// <summary>
/// Represents a strongly-typed model name identifier.
/// </summary>
public record ModelName
{
    /// <summary>
    /// Gets the model name value.
    /// </summary>
    public string Value { get; init; }
    
    /// <summary>
    /// Initializes a new instance of the ModelName class.
    /// </summary>
    /// <param name="value">The model name value.</param>
    /// <exception cref="ArgumentException">Thrown when value is null, empty, or whitespace.</exception>
    public ModelName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Model name cannot be empty or whitespace", nameof(value));
        Value = value;
    }
    
    /// <summary>
    /// Returns a string representation of the model name.
    /// </summary>
    /// <returns>The model name value.</returns>
    public override string ToString() => Value;
}