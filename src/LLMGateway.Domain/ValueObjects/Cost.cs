namespace LLMGateway.Domain.ValueObjects;

/// <summary>
/// Represents a monetary cost with hardcoded EUR currency.
/// </summary>
public record Cost
{
    /// <summary>
    /// Gets the monetary amount.
    /// </summary>
    public decimal Amount { get; init; }
    
    /// <summary>
    /// Gets the currency code (hardcoded to EUR).
    /// </summary>
    public string Currency => "EUR"; // Hardcoded, read-only
    
    /// <summary>
    /// Initializes a new instance of the Cost class.
    /// </summary>
    /// <param name="amount">The monetary amount.</param>
    /// <exception cref="ArgumentException">Thrown when amount is negative.</exception>
    public Cost(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Cost cannot be negative", nameof(amount));
        Amount = amount;
    }
    
    /// <summary>
    /// Returns a string representation of the cost.
    /// </summary>
    /// <returns>The formatted cost string.</returns>
    public override string ToString() => $"{Amount:F4} {Currency}";
}