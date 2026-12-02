using BlazorEfCoreTutorial.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlazorEfCoreTutorial.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(p => p.Code)
            .IsUnique();

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Category)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(p => p.Category);
        builder.HasIndex(p => p.Status);

        builder.Property(p => p.Price)
            .HasPrecision(18, 2);

        builder.Property(p => p.StockQuantity)
            .IsRequired();

        // EF Core 10 Complex Property (Value Object)
        builder.ComplexProperty(p => p.SupplierContact, sc =>
        {
            sc.Property(c => c.ContactPerson)
                .HasMaxLength(50)
                .HasColumnName("SupplierContactPerson");

            sc.Property(c => c.Email)
                .HasMaxLength(100)
                .HasColumnName("SupplierEmail");

            sc.Property(c => c.Phone)
                .HasMaxLength(30)
                .HasColumnName("SupplierPhone");
        });

        // EF Core 10 JSON Column 매핑
        builder.OwnsOne(p => p.Attributes, ab =>
        {
            ab.ToJson();
            ab.Ignore(x => x.Specs);
        });

        // 낙관적 동시성 제어 토큰 (SQL Server ROWVERSION)
        builder.Property(p => p.RowVersion)
            .IsRowVersion();

        builder.Property(p => p.CreatedAt)
            .IsRequired();
    }
}
