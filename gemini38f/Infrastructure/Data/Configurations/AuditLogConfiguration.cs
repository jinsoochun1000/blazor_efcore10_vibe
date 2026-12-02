using BlazorEfCoreTutorial.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlazorEfCoreTutorial.Infrastructure.Data.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.OperationType)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(a => a.OperationType);
        builder.HasIndex(a => a.ExecutedAt);

        builder.Property(a => a.Description)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(a => a.Details)
            .HasMaxLength(4000);
    }
}
