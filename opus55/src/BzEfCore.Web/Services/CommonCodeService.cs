using BzEfCore.Web.Domain.Entities;
using BzEfCore.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BzEfCore.Web.Services;

public interface ICommonCodeService
{
    Task<List<CommCodeGroup>> GetAllGroupsAsync();
    Task<List<CommCode>> GetCodesByGroupAsync(string groupCode, bool activeOnly = true);
    Task<Dictionary<string, List<CommCode>>> GetCodesByGroupsAsync(IEnumerable<string> groupCodes);
    Task<CommCode?> GetCodeAsync(string groupCode, string code);
    Task SaveCodeAsync(CommCode code, bool isNew);
    Task DeleteCodeAsync(string groupCode, string code);
}

public sealed class CommonCodeService(
    IDbContextFactory<AppDbContext> dbFactory,
    ILogger<CommonCodeService> logger) : ICommonCodeService
{
    public async Task<List<CommCodeGroup>> GetAllGroupsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.CommCodeGroups
            .AsNoTracking()
            .OrderBy(g => g.GroupCode)
            .ToListAsync();
    }

    public async Task<List<CommCode>> GetCodesByGroupAsync(string groupCode, bool activeOnly = true)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var query = db.CommCodes
            .AsNoTracking()
            .Where(c => c.GroupCode == groupCode);

        if (activeOnly)
        {
            query = query.Where(c => c.IsUse);
        }

        return await query
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Code)
            .ToListAsync();
    }

    public async Task<Dictionary<string, List<CommCode>>> GetCodesByGroupsAsync(IEnumerable<string> groupCodes)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var groupList = groupCodes.Distinct().ToList();

        var codes = await db.CommCodes
            .AsNoTracking()
            .Where(c => groupList.Contains(c.GroupCode) && c.IsUse)
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        return codes
            .GroupBy(c => c.GroupCode)
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    public async Task<CommCode?> GetCodeAsync(string groupCode, string code)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.CommCodes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.GroupCode == groupCode && c.Code == code);
    }

    public async Task SaveCodeAsync(CommCode code, bool isNew)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        if (isNew)
        {
            db.CommCodes.Add(code);
        }
        else
        {
            db.CommCodes.Update(code);
        }
        await db.SaveChangesAsync();
    }

    public async Task DeleteCodeAsync(string groupCode, string code)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        // EF Core ExecuteDeleteAsync 직접 삭제
        await db.CommCodes
            .Where(c => c.GroupCode == groupCode && c.Code == code)
            .ExecuteDeleteAsync();
    }
}
