using LLMGateway.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LLMGateway.Infrastructure.Persistence;

/// <summary>
/// Entity Framework Core database context for the LLM Gateway.
/// </summary>
public class GatewayDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the GatewayDbContext class.
    /// </summary>
    /// <param name="options">The DbContext options.</param>
    public GatewayDbContext(DbContextOptions<GatewayDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Gets or sets the DbSet for RequestLog entities.
    /// </summary>
    public DbSet<RequestLog> RequestLogs => Set<RequestLog>();

    /// <summary>
    /// Configures the model mappings for the database context.
    /// </summary>
    /// <param name="modelBuilder">The model builder instance.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GatewayDbContext).Assembly);
    }
}