using LLMGateway.Application.Interfaces;
using LLMGateway.Domain.Entities;
using LLMGateway.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;

namespace LLMGateway.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implementation of the RequestLog repository using Entity Framework Core.
/// </summary>
public class RequestLogRepository : IRequestLogRepository
{
    private readonly GatewayDbContext _context;
    private readonly ILogger<RequestLogRepository> _logger;

    /// <summary>
    /// Initializes a new instance of the RequestLogRepository class.
    /// </summary>
    /// <param name="context">The database context.</param>
    /// <param name="logger">The logger instance.</param>
    public RequestLogRepository(
        GatewayDbContext context,
        ILogger<RequestLogRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Adds a new request log to the repository asynchronously.
    /// </summary>
    /// <param name="requestLog">The request log to add.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The added request log.</returns>
    public async Task<RequestLog> AddAsync(RequestLog requestLog, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Adding RequestLog {Id} to database", requestLog.Id);
        await _context.RequestLogs.AddAsync(requestLog, cancellationToken);
        return requestLog;
    }

    /// <summary>
    /// Retrieves a request log by its unique identifier asynchronously.
    /// </summary>
    /// <param name="id">The unique identifier of the request log.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request log if found; otherwise, null.</returns>
    public async Task<RequestLog?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Retrieving RequestLog {Id} from database", id);
        return await _context.RequestLogs.FindAsync(new object[] { id }, cancellationToken);
    }

    /// <summary>
    /// Saves changes made to the repository asynchronously.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Saving changes to database");
        await _context.SaveChangesAsync(cancellationToken);
    }
}