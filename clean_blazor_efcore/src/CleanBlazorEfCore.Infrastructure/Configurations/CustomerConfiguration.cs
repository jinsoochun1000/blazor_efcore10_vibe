using CleanBlazorEfCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanBlazorEfCore.Infrastructure.Configurations;

/// <summary>
/// TB_CUST 엔티티 매핑 설정 (EF Core 10 Fluent API)
/// </summary>
public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("TB_CUST");

        builder.HasKey(c => c.CustId);

        builder.Property(c => c.CustId)
            .HasColumnName("CUST_ID")
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(c => c.CustNm)
            .HasColumnName("CUST_NM")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.PasswdHash)
            .HasColumnName("PASSWD_HASH")
            .HasMaxLength(256)
            .IsUnicode(false)
            .IsRequired();
    }
}
