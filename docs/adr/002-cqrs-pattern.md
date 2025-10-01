# ADR-002: CQRS Pattern

**Status:** Accepted  
**Date:** 2025-10-01  
**Decision Makers:** Stefan  
**Tags:** architecture, design-patterns, cqrs

## Context

The Application layer needs a pattern for handling requests from the API layer. We must decide how to structure use cases, orchestrate domain services, and separate read vs. write operations.

## Decision

We will implement **Command Query Responsibility Segregation (CQRS)** using the **MediatR library** to separate commands (writes) from queries (reads).

## Rationale

### Why CQRS for This Use Case

**Problem:**
- LLM Gateway has distinct read patterns (request logs, health checks) and write patterns (send completion, log requests)
- Write operations are complex: route model → call provider → calculate cost → persist log
- Read operations are simple: retrieve logs for monitoring/dashboards
- Different scalability requirements: writes are latency-sensitive, reads can be cached

**CQRS Benefits:**
- **Separation of concerns**: Write logic (commands) separated from read logic (queries)
- **Single Responsibility**: Each handler does one thing well
- **Optimized reads**: Queries can bypass domain logic and query database directly
- **Testability**: Each command/query handler is independently testable
- **Clear intent**: `SendChatCompletionCommand` vs. `GetRequestLogQuery` makes purpose obvious

### Why MediatR Library

**Alternatives Considered:**

**Option 1: Manual command/query handlers**
- Requires custom dispatcher/mediator implementation
- More boilerplate code
- No built-in pipeline behaviors (validation, logging)

**Option 2: Custom event bus**
- Overkill for in-process communication
- Adds unnecessary complexity

**Option 3: MediatR** (chosen)
- Industry-standard library in .NET ecosystem
- Built-in pipeline behaviors for cross-cutting concerns
- Simple `IRequest<T>` and `IRequestHandler<T>` interfaces
- Supports both synchronous and asynchronous operations
- Minimal learning curve

**MediatR Advantages:**
- **Decoupling**: Controllers don't know about handler implementations
- **Pipeline behaviors**: Add validation, logging, transactions as behaviors
- **Dependency injection**: Automatic handler registration
- **Clear contracts**: Request/response types are explicit

### Command/Query Separation

**Commands (Writes):**
- Mutate system state
- Return a result (e.g., `ChatResponse`)
- May trigger side effects (logging, events)
- **Example:** `SendChatCompletionCommand` → calls provider, persists log, returns response

**Queries (Reads):**
- Do not mutate state
- Return data for display/monitoring
- Can query database directly (bypass domain logic)
- **Example:** `GetRequestLogQuery` → retrieves logs from database

**Structure:**
```
Application/
├── Commands/
│   └── SendChatCompletion/
│       ├── SendChatCompletionCommand.cs
│       ├── SendChatCompletionCommandHandler.cs
│       └── SendChatCompletionCommandValidator.cs
└── Queries/
    └── GetRequestLog/
        ├── GetRequestLogQuery.cs
        └── GetRequestLogQueryHandler.cs
```

### Pipeline Behaviors

MediatR supports cross-cutting concerns via pipeline behaviors:

**Validation Behavior (FluentValidation):**
Validates commands before handler execution, throws `ValidationException` if invalid.

**Logging Behavior:**
Logs request/response with correlation IDs.

**Transaction Behavior (future):**
Wraps handler in database transaction.

## Implementation Guidelines

### Command Example
```csharp
// Command definition
public record SendChatCompletionCommand(
    IEnumerable<Message> Messages,
    string? Model = null,
    decimal? Temperature = null
) : IRequest<ChatResponse>;

// Handler
public class SendChatCompletionCommandHandler 
    : IRequestHandler<SendChatCompletionCommand, ChatResponse>
{
    public async Task<ChatResponse> Handle(
        SendChatCompletionCommand command, 
        CancellationToken cancellationToken)
    {
        // 1. Route model
        // 2. Call provider
        // 3. Calculate cost
        // 4. Persist log
        // 5. Return response
    }
}
```

### Query Example
```csharp
// Query definition
public record GetRequestLogQuery(int Count = 10) 
    : IRequest<IEnumerable<RequestLogDto>>;

// Handler
public class GetRequestLogQueryHandler 
    : IRequestHandler<GetRequestLogQuery, IEnumerable<RequestLogDto>>
{
    public async Task<IEnumerable<RequestLogDto>> Handle(
        GetRequestLogQuery query, 
        CancellationToken cancellationToken)
    {
        // Query database directly, map to DTOs
    }
}
```

## Consequences

### Positive

- **Clear responsibilities**: Each handler has single purpose
- **Testability**: Handlers are isolated, easy to mock dependencies
- **Extensibility**: Add behaviors without modifying existing handlers
- **Maintainability**: New features = new commands/queries, no modification of existing code
- **Portfolio value**: CQRS + MediatR is industry best practice

### Negative

- **More files**: Each use case requires command + handler (minimum 2 files)
- **Indirection**: Adds layer between controller and domain logic
- **Learning curve**: Developers must understand MediatR and pipeline behaviors

### Mitigation

- Follow **DRY principle**: Share common logic via domain services
- Keep handlers thin—delegate to domain/infrastructure services
- Use clear naming conventions: `{Action}{Entity}Command/Query`
- Document pipeline behaviors in README

## Alternatives Considered

### 1. Traditional Service Layer
**Rejected because:**
- Services become fat classes with many methods
- Difficult to test individual operations
- No clear separation between reads and writes

### 2. Event Sourcing + CQRS
**Deferred because:**
- Overkill for MVP scope
- Adds complexity with event store
- May consider in Phase 5 (observability) if needed

### 3. Vertical Slice Architecture
**Not chosen because:**
- Less structure—features are self-contained but harder to enforce patterns
- Better for smaller teams or exploratory projects
- Clean Architecture + CQRS provides better guardrails

## Future Considerations

- **Event publishing**: MediatR supports `INotification` for domain events
- **Streaming queries**: For large datasets, consider IAsyncEnumerable
- **Read models**: If read patterns diverge significantly, create dedicated read-optimized models

## Related Decisions

- **ADR-001**: CQRS fits naturally into Clean Architecture's Application layer
- **ADR-004**: PostgreSQL supports both transactional writes and fast reads

## References

- CQRS by Martin Fowler: https://martinfowler.com/bliki/CQRS.html
- MediatR GitHub: https://github.com/jbogard/MediatR
- CQRS Journey (Microsoft): https://learn.microsoft.com/en-us/previous-versions/msp-n-p/jj554200(v=pandp.10)