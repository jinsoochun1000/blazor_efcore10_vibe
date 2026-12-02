using BzEfCore.Web.Domain.Common;

namespace BzEfCore.Web.Domain.Entities;

/// <summary>공통코드 그룹 (TB_COMM_CODE_GROUP)</summary>
public class CommCodeGroup : AuditableEntity
{
    public string GroupCode { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public bool IsUse { get; set; } = true;

    public ICollection<CommCode> Codes { get; set; } = [];
}

/// <summary>공통코드 상세 (TB_COMM_CODE) - 복합키(GroupCode + Code)</summary>
public class CommCode : AuditableEntity
{
    public string GroupCode { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string CodeName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsUse { get; set; } = true;
    /// <summary>확장 속성 1 (예: 직급 레벨, 등급 할인율, UI 색상 등)</summary>
    public string? Attr1 { get; set; }
    /// <summary>확장 속성 2</summary>
    public string? Attr2 { get; set; }
    public string? Remark { get; set; }

    public CommCodeGroup Group { get; set; } = null!;
}
