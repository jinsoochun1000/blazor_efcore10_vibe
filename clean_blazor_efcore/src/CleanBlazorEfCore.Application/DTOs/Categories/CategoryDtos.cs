using System.ComponentModel.DataAnnotations;

namespace CleanBlazorEfCore.Application.DTOs.Categories;

public class CategoryDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public int ProductCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CategoryOptionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CategoryCreateOrUpdateDto
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "카테고리 코드는 필수입니다.")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "코드는 2~30자여야 합니다.")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "카테고리명은 필수입니다.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "카테고리명은 2~100자여야 합니다.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "설명은 최대 500자까지 가능합니다.")]
    public string? Description { get; set; }

    public int DisplayOrder { get; set; } = 1;
    public bool IsActive { get; set; } = true;
}
