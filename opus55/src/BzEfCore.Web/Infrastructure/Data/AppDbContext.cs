using BzEfCore.Web.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BzEfCore.Web.Infrastructure.Data;

/// <summary>
/// 애플리케이션 DbContext. Identity 테이블을 포함하며 모든 테이블은 "TB_" 접두사를 사용한다.
/// Blazor Interactive Server 환경에서는 반드시 <see cref="IDbContextFactory{TContext}"/> 로 짧은 수명으로 생성/해제한다.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser, AppRole, string>(options)
{
    public DbSet<CommCodeGroup> CommCodeGroups => Set<CommCodeGroup>();
    public DbSet<CommCode> CommCodes => Set<CommCode>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // IEntityTypeConfiguration<T> 구현체 일괄 적용 (Configurations 폴더)
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Identity 테이블명 → TB_ 접두사 규칙 적용
        builder.Entity<AppUser>(b =>
        {
            b.ToTable("TB_USER");
            b.Property(u => u.DisplayName).HasMaxLength(50);
        });
        builder.Entity<AppRole>(b =>
        {
            b.ToTable("TB_ROLE");
            b.Property(r => r.Description).HasMaxLength(200);
        });
        builder.Entity<IdentityUserRole<string>>().ToTable("TB_USER_ROLE");
        builder.Entity<IdentityUserClaim<string>>().ToTable("TB_USER_CLAIM");
        builder.Entity<IdentityUserLogin<string>>().ToTable("TB_USER_LOGIN");
        builder.Entity<IdentityUserToken<string>>().ToTable("TB_USER_TOKEN");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("TB_ROLE_CLAIM");
    }

    /// <summary>모델 전역 규칙(Pre-convention configuration)</summary>
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // 모든 decimal 기본 정밀도: decimal(18,2)
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        // DateTime 은 datetime2(3) 으로 저장 (밀리초 정밀도)
        configurationBuilder.Properties<DateTime>().HaveColumnType("datetime2(3)");
    }
}
