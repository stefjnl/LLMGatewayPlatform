using LLMGateway.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LLMGateway.Infrastructure.Persistence.Configurations;

/// <summary>
/// Entity Framework Core configuration for the RequestLog entity.
/// </summary>
public class RequestLogConfiguration : IEntityTypeConfiguration<RequestLog>
{
    /// <summary>
    /// Configures the RequestLog entity mapping.
    /// </summary>
    /// <param name="builder">The entity type builder.</param>
    public void Configure(EntityTypeBuilder<RequestLog> builder)
    {
        builder.ToTable("request_logs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.Timestamp)
            .HasColumnName("timestamp")
            .IsRequired();

        builder.OwnsOne(x => x.ModelUsed, modelName =>
        {
            modelName.Property(m => m.Value)
                .HasColumnName("model_used")
                .HasMaxLength(100)
                .IsRequired();
        });

        builder.OwnsOne(x => x.Tokens, tokens =>
        {
            tokens.Property(t => t.PromptTokens)
                .HasColumnName("prompt_tokens")
                .IsRequired();

            tokens.Property(t => t.CompletionTokens)
                .HasColumnName("completion_tokens")
                .IsRequired();
        });

        builder.OwnsOne(x => x.EstimatedCost, cost =>
        {
            cost.Property(c => c.Amount)
                .HasColumnName("estimated_cost_eur")
                .HasPrecision(10, 6)
                .IsRequired();
        });

        builder.Property(x => x.DurationMs)
            .HasColumnName("duration_ms")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasMaxLength(20)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(x => x.ErrorMessage)
            .HasColumnName("error_message")
            .HasMaxLength(1000);

        builder.Property(x => x.TenantId)
            .HasColumnName("tenant_id");

        builder.HasIndex(x => x.Timestamp)
            .HasDatabaseName("ix_request_logs_timestamp");

        builder.HasIndex(x => x.Status)
            .HasDatabaseName("ix_request_logs_status");
    }
}