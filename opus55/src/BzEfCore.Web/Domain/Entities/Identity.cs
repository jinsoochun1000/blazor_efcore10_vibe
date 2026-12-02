using Microsoft.AspNetCore.Identity;

namespace BzEfCore.Web.Domain.Entities;

/// <summary>애플리케이션 사용자 (ASP.NET Core Identity → TB_USER)</summary>
public class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    /// <summary>연결된 사원 ID (선택)</summary>
    public int? EmpId { get; set; }
}

/// <summary>애플리케이션 역할 (ASP.NET Core Identity → TB_ROLE)</summary>
public class AppRole : IdentityRole
{
    public string? Description { get; set; }
}
