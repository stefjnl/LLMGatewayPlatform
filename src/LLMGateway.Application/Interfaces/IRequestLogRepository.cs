using LLMGateway.Domain.Entities;

namespace LLMGateway.Application.Interfaces;

/// <summary>
/// Defines the contract for RequestLog repository operations following Clean Architecture principles.
/// </summary>
public interface IRequestLogRepository
{
    /// <summary>
    /// Adds a new request log to the repository asynchronously.
    /// </summary>
    /// <param name="requestLog">The request log to add.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The added request log.</returns>
    Task<RequestLog> AddAsync(RequestLog requestLog, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a request log by its unique identifier asynchronously.
    /// </summary>
    /// <param name="id">The unique identifier of the request log.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request log if found; otherwise, null.</returns>
    Task<RequestLog?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves changes made to the repository asynchronously.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}