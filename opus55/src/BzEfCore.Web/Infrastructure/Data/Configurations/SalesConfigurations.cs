using BzEfCore.Web.Domain.Constants;
using BzEfCore.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BzEfCore.Web.Infrastructure.Data.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> b)
    {
        b.ToTable("TB_CUSTOMER", t => t.HasComment("고객사"));
        b.Property(e => e.CustomerCode).HasMaxLength(20).IsUnicode(false);
        b.Property(e => e.CustomerName).HasMaxLength(100).IsRequired();
        b.Property(e => e.BizRegNo).HasMaxLength(12).IsUnicode(false);
        b.Property(e => e.CeoName).HasMaxLength(50);
        b.Property(e => e.TypeCode).HasMaxLength(30).IsUnicode(false);
        b.Property(e => e.GradeCode).HasMaxLength(30).IsUnicode(false);
        b.Property(e => e.RegionCode).HasMaxLength(30).IsUnicode(false);
        b.Property(e => e.Phone).HasMaxLength(20).IsUnicode(false);
        b.Property(e => e.Email).HasMaxLength(100);
        b.Property(e => e.Memo).HasMaxLength(1000);
        b.Property(e => e.CreditLimit).HasPrecision(18, 0);
        b.Property(e => e.RowVersion).IsRowVersion();
        b.ComplexProperty(e => e.Address, a => a.MapAddress());

        // EF Core 10: 복합 타입 컬렉션을 JSON 배열 컬럼으로 매핑
        b.ComplexCollection(e => e.Contacts, c => c.ToJson("ContactsJson"));
        b.ConfigureAudit();

        b.HasIndex(e => e.CustomerCode).IsUnique();
        b.HasIndex(e => e.CustomerName);
        b.HasIndex(e => new { e.GradeCode, e.RegionCode });

        b.HasQueryFilter(QueryFilterNames.SoftDelete, e => !e.IsDeleted);
    }
}

public sealed class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
{
    public void Configure(EntityTypeBuilder<ProductCategory> b)
    {
        b.ToTable("TB_PRODUCT_CATEGORY", t => t.HasComment("상품 분류"));
        b.Property(e => e.CategoryCode).HasMaxLength(20).IsUnicode(false);
        b.Property(e => e.CategoryName).HasMaxLength(100).IsRequired();
        b.Property(e => e.IsUse).HasDefaultValue(true);
        b.HasIndex(e => e.CategoryCode).IsUnique();
        b.ConfigureAudit();
    }
}

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {
        b.ToTable("TB_PRODUCT", t =>
        {
            t.HasComment("상품");
            t.HasCheckConstraint("CK_TB_PRODUCT_StockQty", "[StockQty] >= 0");
            t.HasCheckConstraint("CK_TB_PRODUCT_UnitPrice", "[UnitPrice] >= 0");
        });
        b.Property(e => e.ProductCode).HasMaxLength(20).IsUnicode(false);
        b.Property(e => e.ProductName).HasMaxLength(200).IsRequired();
        b.Property(e => e.UnitCode).HasMaxLength(30).IsUnicode(false);
        b.Property(e => e.IsActive).HasDefaultValue(true);
        b.Property(e => e.RowVersion).IsRowVersion();

        // EF Core 10: 복합 타입을 단일 JSON 객체 컬럼으로 매핑
        b.ComplexProperty(e => e.Spec, s => s.ToJson("SpecJson"));
        // Primitive Collection (List<string>) → JSON 배열 nvarchar(max), OPENJSON 으로 쿼리
        b.PrimitiveCollection(e => e.Tags).HasMaxLength(1000);
        b.ConfigureAudit();

        b.HasIndex(e => e.ProductCode).IsUnique();
        b.HasIndex(e => new { e.CategoryId, e.IsActive });
        b.HasIndex(e => e.ProductName);

        b.HasOne(e => e.Category).WithMany(c => c.Products)
            .HasForeignKey(e => e.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasQueryFilter(QueryFilterNames.SoftDelete, e => !e.IsDeleted);
    }
}

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.ToTable("TB_ORDER", t => t.HasComment("주문 헤더"));
        b.Property(e => e.OrderNo).HasMaxLength(20).IsUnicode(false);
        b.Property(e => e.StatusCode).HasMaxLength(30).IsUnicode(false);
        b.Property(e => e.PayMethodCode).HasMaxLength(30).IsUnicode(false);
        b.Property(e => e.Memo).HasMaxLength(500);
        b.Property(e => e.TotalAmount).HasPrecision(18, 0);
        b.Property(e => e.RowVersion).IsRowVersion();
        b.ComplexProperty(e => e.ShipAddress, a => a.MapAddress("Ship"));
        b.ConfigureAudit();

        b.HasIndex(e => e.OrderNo).IsUnique();
        b.HasIndex(e => new { e.OrderDate, e.StatusCode });
        b.HasIndex(e => e.CustomerId);
        b.HasIndex(e => e.EmpId);

        b.HasOne(e => e.Customer).WithMany(c => c.Orders)
            .HasForeignKey(e => e.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(e => e.Employee).WithMany(emp => emp.Orders)
            .HasForeignKey(e => e.EmpId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> b)
    {
        b.ToTable("TB_ORDER_ITEM", t =>
        {
            t.HasComment("주문 상세");
            t.HasCheckConstraint("CK_TB_ORDER_ITEM_Qty", "[Qty] > 0");
        });
        b.Property(e => e.UnitPrice).HasPrecision(18, 0);
        // 계산 열(PERSISTED): 애플리케이션은 읽기만 하고 DB 가 값을 계산
        b.Property(e => e.Amount).HasPrecision(18, 0)
            .HasComputedColumnSql("CONVERT(decimal(18,0), [Qty] * [UnitPrice])", stored: true);
        b.HasIndex(e => new { e.OrderId, e.LineNo }).IsUnique();
        b.HasIndex(e => e.ProductId);

        b.HasOne(e => e.Order).WithMany(o => o.Items)
            .HasForeignKey(e => e.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        b.HasOne(e => e.Product).WithMany()
            .HasForeignKey(e => e.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
