using BlazorEfCoreTutorial.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlazorEfCoreTutorial.Infrastructure.Data;

/// <summary>
/// EF Core 10 메인 데이터베이스 컨텍스트
/// C# 14 Primary Constructor 적용
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 현재 어셈블리 내 모든 IEntityTypeConfiguration 구현체 자동 등록
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
