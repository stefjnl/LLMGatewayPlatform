# ADR-001: Clean Architecture + Onion Pattern

**Status:** Accepted  
**Date:** 2025-10-01  
**Decision Makers:** Stefan  
**Tags:** architecture, design-patterns

## Context

The LLM Gateway platform requires a maintainable, testable architecture that supports enterprise requirements while remaining flexible for rapid iteration. We need to decide on the overall architectural pattern that will guide development.

## Decision

We will implement **Clean Architecture (Onion Architecture)** with strict dependency rules and layer separation.

## Rationale

### Why Clean Architecture Over N-Tier

**N-Tier Architecture Limitations:**
- Tight coupling between layers (UI → Business → Data)
- Database-centric design forces business logic to conform to data structures
- Difficult to test business logic in isolation
- Changes in infrastructure (database, external APIs) ripple through all layers
- Domain logic often leaks into application or presentation layers

**Clean Architecture Benefits:**
- **Domain-centric design**: Business logic is independent of frameworks and infrastructure
- **Dependency inversion**: All dependencies point inward toward the domain
- **Testability**: Domain and application logic can be tested without infrastructure
- **Flexibility**: Easy to swap databases, UI frameworks, or external services
- **Clear boundaries**: Each layer has explicit responsibilities

### Layer Responsibilities

**Domain Layer (Core):**
- Contains enterprise business rules and domain logic
- Defines entities, value objects, domain services, and aggregates
- Declares interfaces for external dependencies (repositories, providers)
- **Zero dependencies** on other layers or external frameworks
- **Example:** `RequestLog` entity, `ModelName` value object, `IModelRouter` interface

**Application Layer (Use Cases):**
- Implements application-specific business rules
- Orchestrates domain objects to fulfill use cases
- Contains commands, queries, handlers (CQRS pattern)
- Depends **only on Domain layer**
- Defines DTOs for external communication
- **Example:** `SendChatCompletionCommandHandler`, `ChatRequest` DTO

**Infrastructure Layer (External Concerns):**
- Implements interfaces defined in Domain layer
- Handles external services: databases, APIs, file systems
- Contains EF Core contexts, HTTP clients, provider implementations
- Depends on **Domain and Application layers**
- **Example:** `OpenRouterClient`, `RequestLogRepository`, `GatewayDbContext`

**API Layer (Presentation):**
- Entry point for external clients
- Contains controllers, middleware, configuration
- Minimal logic—delegates to Application layer via MediatR
- Depends on **Application and Infrastructure layers**
- **Example:** `ChatCompletionController`, `ApiKeyAuthMiddleware`

### Dependency Rules

```
┌─────────────────────────────────────┐
│         API Layer                   │
│  (Controllers, Middleware)          │
└────────────┬────────────────────────┘
             │ depends on
             ▼
┌─────────────────────────────────────┐
│      Application Layer              │
│  (Commands, Queries, Handlers)      │
└────────────┬────────────────────────┘
             │ depends on
             ▼
┌─────────────────────────────────────┐
│         Domain Layer                │
│  (Entities, Interfaces)             │ ◄─── implements
└─────────────────────────────────────┘        │
                                               │
                                    ┌──────────┴──────────┐
                                    │ Infrastructure Layer│
                                    │ (Repositories, APIs)│
                                    └─────────────────────┘
```

**Critical Rule:** Dependencies flow **inward only**. Domain never depends on Application, Infrastructure, or API.

### Enforcing Boundaries

- **No direct database access** from Application layer—always through repository interfaces
- **No entity exposure** outside Domain—use DTOs in Application layer
- **No business logic** in Infrastructure—only technical implementations
- **No framework coupling** in Domain—pure C# with no external packages

## Consequences

### Positive

- **Testability**: Can unit test domain and application logic without databases or external APIs
- **Maintainability**: Clear separation of concerns makes code easier to understand and modify
- **Flexibility**: Can replace PostgreSQL with MongoDB without touching domain logic
- **Parallel development**: Teams can work on different layers independently
- **Portfolio value**: Demonstrates enterprise-grade architectural knowledge

### Negative

- **Initial complexity**: More files and abstractions compared to simple N-tier
- **Learning curve**: Developers must understand dependency inversion and interface segregation
- **Overhead for simple operations**: CRUD operations require more layers of indirection

### Mitigation

- Follow the **15-20 minute implementation** philosophy—avoid over-engineering
- Create interfaces **only when multiple implementations exist or are planned**
- Use fat services within a single layer rather than excessive abstraction
- Comprehensive README and ADRs to onboard new developers

## Alternatives Considered

### 1. N-Tier Architecture
**Rejected because:**
- Tight coupling makes testing difficult
- Database schema drives design rather than domain
- Infrastructure changes ripple through all layers

### 2. Hexagonal Architecture (Ports & Adapters)
**Not chosen because:**
- More conceptually complex (ports, adapters terminology)
- Clean Architecture is more widely understood in .NET community
- Functionally similar to Clean Architecture but with different naming

### 3. Modular Monolith
**Deferred because:**
- Overkill for MVP scope
- Better suited for larger teams or multi-bounded contexts
- Can evolve toward this if project grows

## Related Decisions

- **ADR-002**: CQRS pattern chosen for Application layer
- **ADR-005** (future): May evolve to modular monolith if scope expands beyond single bounded context

## References

- Clean Architecture by Robert C. Martin
- .NET Microservices: Architecture for Containerized .NET Applications (Microsoft)
- https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html