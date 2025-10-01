# Final PRD: Enterprise LLM Gateway Platform

## 1. Product Vision

**One-liner:** Clean Architecture middleware platform that routes LLM requests across providers with enterprise governance—built to showcase production-grade .NET architecture for AI-powered enterprise systems.

**Success criteria:**
- Demonstrates all resume gap skills in working code
- Deployable on Azure free tier initially, scalable to production
- Portfolio piece showing enterprise AI integration with proper architectural patterns

## 2. Core Problem

Your existing projects show AI experimentation. Missing: **production-grade enterprise middleware** following Clean Architecture principles that handles routing, security, observability, and governance at scale.

## 3. MVP Scope - What You MUST Build First

### Core Gateway (Week 1-2)
**Must have:**
- Single endpoint: `POST /v1/chat/completions`
- Integrate NanoGpt (3 models: glm-4.6, DeepSeek-V3.1, Kimi-K2)
- Model router with 3 rules (specified, token-based, default)
- Cost tracking to PostgreSQL
- API key authentication (header validation)
- Health check endpoint
- Serilog structured logging
- CQRS pattern for commands/queries

**Design documents required before coding:**
1. API contract (OpenAPI spec)
2. Router decision tree (your 3 rules)
3. Database schema (PostgreSQL)
4. Polly retry configuration

**Acceptance criteria:**
- Test classes successfully call API
- Database logs token count + estimated cost
- Provider failure triggers fallback model
- `/health` returns 200
- Logs contain correlation IDs
- Clean Architecture layers properly separated

### What's EXCLUDED from MVP:
- OAuth2 (Phase 2)
- Multi-tenancy (Phase 2)
- PII guardrails (Phase 2)
- OpenTelemetry (Phase 5)
- Azure Service Bus (Phase 3)
- MCP integration (Phase 4)
- Streaming responses (Phase 2)
- Admin UI

## 4. Technical Architecture

### Clean Architecture (Onion) Structure

```
┌─────────────────────────────────────────────────────┐
│                    API Layer                        │
│  - Controllers/Endpoints                            │
│  - Middleware (Auth, Logging, Error Handling)       │
│  - Program.cs / Aspire AppHost                      │
└─────────────────┬───────────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────────┐
│              Application Layer                      │
│  - Commands (SendChatCompletionCommand)             │
│  - Queries (GetRequestLogQuery)                     │
│  - Command/Query Handlers                           │
│  - DTOs (ChatRequest, ChatResponse)                 │
│  - Application Services                             │
└─────────────────┬───────────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────────┐
│                Domain Layer                         │
│  - Entities (RequestLog, ModelConfiguration)        │
│  - Value Objects (TokenCount, Cost, ModelName)      │
│  - Domain Services (IModelRouter, ICostCalculator)  │
│  - Repository Interfaces                            │
│  - Provider Interfaces (ILLMProvider)               │
│  - Enums (ModelType, RequestStatus)                 │
└─────────────────────────────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────────┐
│            Infrastructure Layer                     │
│  - Provider Clients (OpenRouterClient)              │
│  - Repository Implementations (PostgreSQL)          │
│  - External Services                                │
│  - Polly Policies                                   │
│  - Database Context (EF Core)                       │
└─────────────────────────────────────────────────────┘
```

### Request Flow

```
Test Class
    ↓
API Endpoint (POST /v1/chat/completions)
    ↓
Command Handler (SendChatCompletionCommandHandler)
    ↓
Domain Service (IModelRouter.RouteRequest)
    ↓
Infrastructure (ILLMProvider via Polly)
    ↓
Domain Service (ICostCalculator.CalculateCost)
    ↓
Repository (Save RequestLog)
    ↓
Return ChatResponse
```

## 5. Project Structure

```
llm-gateway/
├── src/
│   ├── LLMGateway.Api/                    # .NET 9 Web API
│   │   ├── Controllers/
│   │   │   └── ChatCompletionController.cs
│   │   ├── Middleware/
│   │   │   ├── ApiKeyAuthMiddleware.cs
│   │   │   └── ExceptionHandlingMiddleware.cs
│   │   ├── Program.cs
│   │   └── appsettings.json
│   │
│   ├── LLMGateway.Application/            # CQRS + Use Cases
│   │   ├── Commands/
│   │   │   ├── SendChatCompletion/
│   │   │   │   ├── SendChatCompletionCommand.cs
│   │   │   │   └── SendChatCompletionCommandHandler.cs
│   │   ├── Queries/
│   │   │   ├── GetRequestLog/
│   │   │   │   ├── GetRequestLogQuery.cs
│   │   │   │   └── GetRequestLogQueryHandler.cs
│   │   ├── DTOs/
│   │   │   ├── ChatRequest.cs
│   │   │   ├── ChatResponse.cs
│   │   │   └── Message.cs
│   │   ├── Interfaces/
│   │   │   └── IRequestLogRepository.cs
│   │   └── DependencyInjection.cs
│   │
│   ├── LLMGateway.Domain/                 # Core Business Logic
│   │   ├── Entities/
│   │   │   ├── RequestLog.cs
│   │   │   └── ModelConfiguration.cs
│   │   ├── ValueObjects/
│   │   │   ├── TokenCount.cs
│   │   │   ├── Cost.cs
│   │   │   └── ModelName.cs
│   │   ├── Services/
│   │   │   ├── IModelRouter.cs
│   │   │   ├── ICostCalculator.cs
│   │   │   └── ITokenEstimator.cs
│   │   ├── Interfaces/
│   │   │   └── ILLMProvider.cs
│   │   └── Enums/
│   │       ├── ModelType.cs
│   │       └── RequestStatus.cs
│   │
│   ├── LLMGateway.Infrastructure/         # External Concerns
│   │   ├── Providers/
│   │   │   ├── OpenRouterClient.cs
│   │   │   └── ProviderOptions.cs
│   │   ├── Persistence/
│   │   │   ├── GatewayDbContext.cs
│   │   │   ├── Repositories/
│   │   │   │   └── RequestLogRepository.cs
│   │   │   └── Configurations/
│   │   │       └── RequestLogConfiguration.cs
│   │   ├── Services/
│   │   │   ├── ModelRouter.cs
│   │   │   ├── CostCalculator.cs
│   │   │   └── TokenEstimator.cs
│   │   ├── Resilience/
│   │   │   └── PollyPolicies.cs
│   │   └── DependencyInjection.cs
│   │
│   └── LLMGateway.AppHost/                # .NET Aspire
│       └── Program.cs
│
├── tests/
│   ├── LLMGateway.UnitTests/
│   │   ├── Domain/
│   │   ├── Application/
│   │   └── Infrastructure/
│   └── LLMGateway.IntegrationTests/
│       ├── Api/
│       │   └── ChatCompletionEndpointTests.cs
│       └── TestFixtures/
│           └── WebApplicationFactory.cs
│
├── docs/
│   ├── adr/
│   │   ├── 001-clean-architecture.md
│   │   ├── 002-cqrs-pattern.md
│   │   └── 003-model-routing-strategy.md
│   ├── api-contract.yaml
│   ├── router-logic.md
│   └── database-schema.sql
│
└── README.md
```

## 6. Domain Layer Design

### Entities

```csharp
// LLMGateway.Domain/Entities/RequestLog.cs
public class RequestLog
{
    public Guid Id { get; private set; }
    public DateTime Timestamp { get; private set; }
    public ModelName ModelUsed { get; private set; }
    public TokenCount Tokens { get; private set; }
    public Cost EstimatedCost { get; private set; }
    public int DurationMs { get; private set; }
    public RequestStatus Status { get; private set; }
    public string? ErrorMessage { get; private set; }
    public Guid? TenantId { get; private set; }  // Nullable for MVP
    
    private RequestLog() { } // EF Core
    
    public static RequestLog Create(
        ModelName model, 
        TokenCount tokens, 
        Cost cost, 
        int durationMs)
    {
        return new RequestLog
        {
            Id = Guid.NewGuid(),
            Timestamp = DateTime.UtcNow,
            ModelUsed = model,
            Tokens = tokens,
            EstimatedCost = cost,
            DurationMs = durationMs,
            Status = RequestStatus.Success
        };
    }
    
    public void MarkAsFailed(string error)
    {
        Status = RequestStatus.Failed;
        ErrorMessage = error;
    }
}
```

### Value Objects

```csharp
// LLMGateway.Domain/ValueObjects/TokenCount.cs
public record TokenCount
{
    public int PromptTokens { get; init; }
    public int CompletionTokens { get; init; }
    public int Total => PromptTokens + CompletionTokens;
    
    public TokenCount(int promptTokens, int completionTokens)
    {
        if (promptTokens < 0 || completionTokens < 0)
            throw new ArgumentException("Token counts cannot be negative");
            
        PromptTokens = promptTokens;
        CompletionTokens = completionTokens;
    }
}

// LLMGateway.Domain/ValueObjects/Cost.cs
public record Cost
{
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "USD";
    
    public Cost(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Cost cannot be negative");
        Amount = amount;
    }
}

// LLMGateway.Domain/ValueObjects/ModelName.cs
public record ModelName
{
    public string Value { get; init; }
    
    public ModelName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Model name cannot be empty");
        Value = value;
    }
    
    public static implicit operator string(ModelName model) => model.Value;
    public static implicit operator ModelName(string value) => new(value);
}
```

### Domain Services (Interfaces)

```csharp
// LLMGateway.Domain/Services/IModelRouter.cs
public interface IModelRouter
{
    ModelName RouteRequest(ChatRequest request);
    ModelName GetFallbackModel(ModelName failedModel);
}

// LLMGateway.Domain/Services/ICostCalculator.cs
public interface ICostCalculator
{
    Cost CalculateCost(ModelName model, TokenCount tokens);
}

// LLMGateway.Domain/Services/ITokenEstimator.cs
public interface ITokenEstimator
{
    int EstimateTokens(IEnumerable<Message> messages);
}

// LLMGateway.Domain/Interfaces/ILLMProvider.cs
public interface ILLMProvider
{
    Task<ChatResponse> SendChatCompletionAsync(
        ChatRequest request, 
        CancellationToken cancellationToken = default);
}
```

## 7. Router Logic Implementation

```csharp
// LLMGateway.Infrastructure/Services/ModelRouter.cs
public class ModelRouter : IModelRouter
{
    private readonly ITokenEstimator _tokenEstimator;
    private readonly ILogger<ModelRouter> _logger;
    
    public ModelRouter(ITokenEstimator tokenEstimator, ILogger<ModelRouter> logger)
    {
        _tokenEstimator = tokenEstimator;
        _logger = logger;
    }
    
    public ModelName RouteRequest(ChatRequest request)
    {
        // Rule 1: User specifies model
        if (!string.IsNullOrEmpty(request.Model))
        {
            _logger.LogInformation("Using user-specified model: {Model}", request.Model);
            return new ModelName(request.Model);
        }
        
        // Rule 2: Large context needs
        var tokens = _tokenEstimator.EstimateTokens(request.Messages);
        if (tokens > 10_000)
        {
            _logger.LogInformation(
                "Large context detected ({Tokens} tokens), routing to Kimi-K2", 
                tokens);
            return new ModelName("moonshotai/Kimi-K2-Instruct-0905");
        }
        
        // Rule 3: Default to fast/cheap
        _logger.LogInformation("Using default model: glm-4.6");
        return new ModelName("z-ai/glm-4.6");
    }
    
    public ModelName GetFallbackModel(ModelName failedModel)
    {
        var fallback = failedModel.Value switch
        {
            "z-ai/glm-4.6" => "z-ai/glm-4.6",
            "deepseek-ai/DeepSeek-V3.1-Terminus" => "deepseek-ai/DeepSeek-V3.1-Terminus",
            "moonshotai/Kimi-K2-Instruct-0905" => "moonshotai/Kimi-K2-Instruct-0905",
            _ => throw new InvalidOperationException(
                $"All providers failed. No fallback for model: {failedModel}")
        };
        
        _logger.LogWarning(
            "Provider failed for {FailedModel}, falling back to {FallbackModel}",
            failedModel, fallback);
            
        return new ModelName(fallback);
    }
}
```

## 8. CQRS Implementation

```csharp
// LLMGateway.Application/Commands/SendChatCompletion/SendChatCompletionCommand.cs
public record SendChatCompletionCommand(ChatRequest Request) : IRequest<ChatResponse>;

// LLMGateway.Application/Commands/SendChatCompletion/SendChatCompletionCommandHandler.cs
public class SendChatCompletionCommandHandler 
    : IRequestHandler<SendChatCompletionCommand, ChatResponse>
{
    private readonly IModelRouter _router;
    private readonly ILLMProvider _provider;
    private readonly ICostCalculator _costCalculator;
    private readonly IRequestLogRepository _repository;
    private readonly ILogger<SendChatCompletionCommandHandler> _logger;
    
    public async Task<ChatResponse> Handle(
        SendChatCompletionCommand command, 
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        // 1. Route request
        var model = _router.RouteRequest(command.Request);
        command.Request.Model = model;
        
        try
        {
            // 2. Call provider
            var response = await _provider.SendChatCompletionAsync(
                command.Request, 
                cancellationToken);
            
            stopwatch.Stop();
            
            // 3. Calculate cost
            var tokens = new TokenCount(
                response.Usage.PromptTokens, 
                response.Usage.CompletionTokens);
            var cost = _costCalculator.CalculateCost(model, tokens);
            
            // 4. Log request
            var log = RequestLog.Create(model, tokens, cost, (int)stopwatch.ElapsedMilliseconds);
            await _repository.AddAsync(log, cancellationToken);
            
            return response;
        }
        catch (Exception ex)
        {
            // Handle fallback + logging
            _logger.LogError(ex, "Provider failed for model {Model}", model);
            
            var fallbackModel = _router.GetFallbackModel(model);
            command.Request.Model = fallbackModel;
            
            return await _provider.SendChatCompletionAsync(
                command.Request, 
                cancellationToken);
        }
    }
}
```

## 9. Database Schema (PostgreSQL)

```sql
-- docs/database-schema.sql

CREATE TABLE request_logs (
    id UUID PRIMARY KEY,
    timestamp TIMESTAMPTZ NOT NULL,
    model_used VARCHAR(100) NOT NULL,
    prompt_tokens INTEGER NOT NULL,
    completion_tokens INTEGER NOT NULL,
    estimated_cost_usd DECIMAL(10, 6) NOT NULL,
    duration_ms INTEGER NOT NULL,
    status VARCHAR(20) NOT NULL,
    error_message TEXT,
    tenant_id UUID,
    created_at TIMESTAMPTZ DEFAULT NOW()
);

CREATE INDEX idx_request_logs_timestamp ON request_logs(timestamp DESC);
CREATE INDEX idx_request_logs_model ON request_logs(model_used);
CREATE INDEX idx_request_logs_tenant ON request_logs(tenant_id) WHERE tenant_id IS NOT NULL;
```

## 10. Polly Configuration

```csharp
// LLMGateway.Infrastructure/Resilience/PollyPolicies.cs
public static class PollyPolicies
{
    public static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .Or<TimeoutException>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => 
                    TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryAttempt, context) =>
                {
                    var logger = context.GetLogger();
                    logger.LogWarning(
                        "Retry {RetryAttempt} after {Delay}s due to {Error}",
                        retryAttempt, timespan.TotalSeconds, outcome.Exception?.Message);
                });
    }
    
    // Non-retryable: 401, 403
    private static bool IsTransientError(HttpStatusCode statusCode)
    {
        return statusCode == HttpStatusCode.RequestTimeout
            || statusCode == HttpStatusCode.TooManyRequests
            || (int)statusCode >= 500;
    }
}
```

## 11. API Authentication Middleware

```csharp
// LLMGateway.Api/Middleware/ApiKeyAuthMiddleware.cs
public class ApiKeyAuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    
    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue("X-API-Key", out var apiKey))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { error = "API key required" });
            return;
        }
        
        var validKey = _configuration["ApiKey"];
        if (apiKey != validKey)
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { error = "Invalid API key" });
            return;
        }
        
        await _next(context);
    }
}
```

## 12. Integration Test Example

```csharp
// LLMGateway.IntegrationTests/Api/ChatCompletionEndpointTests.cs
public class ChatCompletionEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    
    [Fact]
    public async Task SendChatCompletion_WithValidRequest_ReturnsSuccess()
    {
        // Arrange
        var request = new ChatRequest
        {
            Messages = new[]
            {
                new Message { Role = "user", Content = "Hello" }
            }
        };
        
        _client.DefaultRequestHeaders.Add("X-API-Key", "test-key");
        
        // Act
        var response = await _client.PostAsJsonAsync("/v1/chat/completions", request);
        
        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<ChatResponse>();
        result.Should().NotBeNull();
        result.Choices.Should().NotBeEmpty();
    }
    
    [Fact]
    public async Task SendChatCompletion_WithLargeContext_RoutesToKimiModel()
    {
        // Arrange
        var longMessage = string.Join(" ", Enumerable.Repeat("word", 15000));
        var request = new ChatRequest
        {
            Messages = new[] { new Message { Role = "user", Content = longMessage } }
        };
        
        _client.DefaultRequestHeaders.Add("X-API-Key", "test-key");
        
        // Act
        var response = await _client.PostAsJsonAsync("/v1/chat/completions", request);
        
        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<ChatResponse>();
        result.Model.Should().Contain("Kimi-K2");
    }
}
```

## 13. ADR Documents Required

**Created:**

1. **ADR-001: Clean Architecture + Onion Pattern**
   - Why Clean Architecture over N-tier
   - Layer responsibilities
   - Dependency rules

2. **ADR-002: CQRS Pattern**
   - Why CQRS for this use case
   - MediatR library choice
   - Command/Query separation

3. **ADR-003: Model Routing Strategy**
   - 3-rule decision tree rationale
   - Fallback model selection
   - Future extensibility

4. **ADR-004: PostgreSQL Over SQL Server**
   - Cost considerations
   - Performance characteristics
   - Docker/Aspire compatibility