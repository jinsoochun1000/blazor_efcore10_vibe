using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorEfCoreTutorial.Domain.Entities;

/// <summary>
/// EF Core 10 JSON Column 매핑용 클래스 (ToJson())
/// MS-SQL의 NVARCHAR(MAX)에 JSON 포맷으로 저장되며 LINQ로 세부 속성 검색 가능
/// </summary>
public class ProductAttributes
{
    public string Manufacturer { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public int WarrantyMonths { get; set; } = 12;
    public List<string> Tags { get; set; } = [];

    [NotMapped]
    public Dictionary<string, string> Specs { get; set; } = [];
}
