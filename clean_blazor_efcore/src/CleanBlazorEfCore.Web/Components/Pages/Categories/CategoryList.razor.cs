using CleanBlazorEfCore.Application.DTOs.Categories;
using CleanBlazorEfCore.Application.Interfaces;
using CleanBlazorEfCore.Web.Components.Dialogs;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace CleanBlazorEfCore.Web.Components.Pages.Categories;

public partial class CategoryList : ComponentBase
{
    [Inject]
    private ICategoryService CategoryService { get; set; } = default!;

    [Inject]
    private IDialogService DialogService { get; set; } = default!;

    [Inject]
    private ISnackbar Snackbar { get; set; } = default!;

    private IReadOnlyList<CategoryDto> _categories = [];
    private bool _loading = true;

    protected override async Task OnInitializedAsync()
    {
        await LoadCategories();
    }

    private async Task LoadCategories()
    {
        _loading = true;
        try
        {
            _categories = await CategoryService.GetAllCategoriesAsync();
        }
        finally
        {
            _loading = false;
        }
    }

    private async Task OpenCreateDialog()
    {
        var parameters = new DialogParameters<CategoryDialog>
        {
            { x => x.IsEditMode, false },
            { x => x.Model, new CategoryCreateOrUpdateDto { DisplayOrder = _categories.Count + 1, IsActive = true } }
        };

        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small, FullWidth = true };
        var dialog = await DialogService.ShowAsync<CategoryDialog>("신규 카테고리 등록", parameters, options);
        var result = await dialog.Result;

        if (result != null && !result.Canceled)
        {
            await LoadCategories();
        }
    }

    private async Task OpenEditDialog(CategoryDto category)
    {
        var parameters = new DialogParameters<CategoryDialog>
        {
            { x => x.IsEditMode, true },
            { x => x.Model, new CategoryCreateOrUpdateDto
                {
                    Id = category.Id,
                    Code = category.Code,
                    Name = category.Name,
                    Description = category.Description,
                    DisplayOrder = category.DisplayOrder,
                    IsActive = category.IsActive
                }
            }
        };

        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small, FullWidth = true };
        var dialog = await DialogService.ShowAsync<CategoryDialog>("카테고리 수정", parameters, options);
        var result = await dialog.Result;

        if (result != null && !result.Canceled)
        {
            await LoadCategories();
        }
    }

    private async Task DeleteCategory(CategoryDto category)
    {
        var confirmed = await DialogService.ShowMessageBoxAsync(
            "카테고리 삭제 확인",
            $"정말로 '{category.Name}' ({category.Code}) 카테고리를 삭제하시겠습니까?\n소속된 상품이 있는 경우 외래키 제약으로 삭제할 수 없습니다.",
            yesText: "삭제",
            cancelText: "취소");

        if (confirmed == true)
        {
            try
            {
                var success = await CategoryService.DeleteCategoryAsync(category.Id);
                if (success)
                {
                    Snackbar.Add("카테고리가 성공적으로 삭제되었습니다.", Severity.Success);
                    await LoadCategories();
                }
            }
            catch (InvalidOperationException ex)
            {
                Snackbar.Add(ex.Message, Severity.Warning);
            }
            catch (Exception ex)
            {
                Snackbar.Add($"삭제 실패: {ex.Message}", Severity.Error);
            }
        }
    }
}
