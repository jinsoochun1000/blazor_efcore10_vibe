using CleanBlazorEfCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanBlazorEfCore.Infrastructure.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Sku)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false);

        builder.HasIndex(p => p.Sku)
            .IsUnique();

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Description)
            .HasMaxLength(1000);

        // EF Core 10 ComplexProperty (값 객체 매핑)
        builder.ComplexProperty(p => p.Pricing, pricingBuilder =>
        {
            pricingBuilder.Property(pr => pr.UnitPrice)
                .HasColumnName("UnitPrice")
                .HasPrecision(18, 2)
                .IsRequired();

            pricingBuilder.Property(pr => pr.CostPrice)
                .HasColumnName("CostPrice")
                .HasPrecision(18, 2)
                .IsRequired();

            pricingBuilder.Property(pr => pr.DiscountRate)
                .HasColumnName("DiscountRate")
                .HasPrecision(5, 2)
                .HasDefaultValue(0.00m);
        });

        builder.Property(p => p.StockQuantity)
            .HasDefaultValue(0);

        builder.Property(p => p.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(p => p.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(p => p.UpdatedAt)
            .IsRequired(false);

        // 낙관적 동시성 제어용 RowVersion 토큰 (MS-SQL rowversion/timestamp 컬럼)
        builder.Property(p => p.RowVersion)
            .IsRowVersion();

        // 인덱스: 카테고리별 조회 및 상태별 필터 성능 최적화
        builder.HasIndex(p => p.CategoryId);
        builder.HasIndex(p => p.Status);
    }
}
