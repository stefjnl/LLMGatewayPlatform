namespace LLMGateway.Application.Interfaces;

/// <summary>
/// Defines the contract for LLM provider client abstraction.
/// </summary>
public interface ILLMProvider
{
    /// <summary>
    /// Sends a chat completion request to the LLM provider.
    /// </summary>
    /// <param name="request">The chat request to send.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The chat response from the provider.</returns>
    Task<ChatResponse> SendChatCompletionAsync(ChatRequest request, CancellationToken cancellationToken);
}

/// <summary>
/// Represents a chat request to be sent to an LLM provider.
/// </summary>
public class ChatRequest
{
    /// <summary>
    /// Gets or sets the model to use for the request.
    /// </summary>
    public string Model { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the messages in the conversation.
    /// </summary>
    public List<ChatMessage> Messages { get; set; } = new();
    
    /// <summary>
    /// Gets or sets the temperature for the request.
    /// </summary>
    public double Temperature { get; set; } = 0.7;
    
    /// <summary>
    /// Gets or sets the maximum tokens to generate.
    /// </summary>
    public int? MaxTokens { get; set; }
}

/// <summary>
/// Represents a message in a chat conversation.
/// </summary>
public class ChatMessage
{
    /// <summary>
    /// Gets or sets the role of the message sender.
    /// </summary>
    public string Role { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the content of the message.
    /// </summary>
    public string Content { get; set; } = string.Empty;
}

/// <summary>
/// Represents a chat response from an LLM provider.
/// </summary>
public class ChatResponse
{
    /// <summary>
    /// Gets or sets the unique identifier for the response.
    /// </summary>
    public string Id { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the object type.
    /// </summary>
    public string Object { get; set; } = "chat.completion";
    
    /// <summary>
    /// Gets or sets the creation timestamp.
    /// </summary>
    public long Created { get; set; }
    
    /// <summary>
    /// Gets or sets the model used for the response.
    /// </summary>
    public string Model { get; set; } = string.Empty;
    
    /// <summary>
    /// Gets or sets the choices in the response.
    /// </summary>
    public List<ChatChoice> Choices { get; set; } = new();
    
    /// <summary>
    /// Gets or sets the usage information.
    /// </summary>
    public ChatUsage? Usage { get; set; }
}

/// <summary>
/// Represents a choice in a chat response.
/// </summary>
public class ChatChoice
{
    /// <summary>
    /// Gets or sets the index of the choice.
    /// </summary>
    public int Index { get; set; }
    
    /// <summary>
    /// Gets or sets the message in the choice.
    /// </summary>
    public ChatMessage Message { get; set; } = new();
    
    /// <summary>
    /// Gets or sets the finish reason.
    /// </summary>
    public string? FinishReason { get; set; }
}

/// <summary>
/// Represents token usage information in a chat response.
/// </summary>
public class ChatUsage
{
    /// <summary>
    /// Gets or sets the number of prompt tokens used.
    /// </summary>
    public int PromptTokens { get; set; }
    
    /// <summary>
    /// Gets or sets the number of completion tokens used.
    /// </summary>
    public int CompletionTokens { get; set; }
    
    /// <summary>
    /// Gets or sets the total number of tokens used.
    /// </summary>
    public int TotalTokens { get; set; }
}