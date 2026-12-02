using BlazorEfCoreTutorial.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlazorEfCoreTutorial.Infrastructure.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.OrderNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(o => o.OrderNumber)
            .IsUnique();

        builder.Property(o => o.CustomerName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(o => o.CustomerPhone)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(o => o.TotalAmount)
            .HasPrecision(18, 2);

        builder.Property(o => o.Status)
            .IsRequired();

        builder.HasIndex(o => o.Status);
        builder.HasIndex(o => o.OrderDate);

        // EF Core 10 Complex Property (배송지 주소 값 객체)
        builder.ComplexProperty(o => o.ShippingAddress, sa =>
        {
            sa.Property(a => a.PostalCode)
                .HasMaxLength(20)
                .HasColumnName("ShippingPostalCode");

            sa.Property(a => a.Street)
                .HasMaxLength(200)
                .HasColumnName("ShippingStreet");

            sa.Property(a => a.DetailAddress)
                .HasMaxLength(200)
                .HasColumnName("ShippingDetailAddress");

            sa.Property(a => a.Note)
                .HasMaxLength(300)
                .HasColumnName("ShippingNote");
        });

        // 낙관적 동시성 제어 토큰 (SQL Server ROWVERSION)
        builder.Property(o => o.RowVersion)
            .IsRowVersion();

        builder.HasMany(o => o.Items)
            .WithOne(i => i.Order)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
