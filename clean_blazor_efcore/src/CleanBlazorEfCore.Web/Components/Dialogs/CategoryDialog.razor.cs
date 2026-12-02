using CleanBlazorEfCore.Application.DTOs.Categories;
using CleanBlazorEfCore.Application.Interfaces;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace CleanBlazorEfCore.Web.Components.Dialogs;

public partial class CategoryDialog : ComponentBase
{
    [CascadingParameter]
    private IMudDialogInstance MudDialog { get; set; } = default!;

    [Inject]
    private ICategoryService CategoryService { get; set; } = default!;

    [Inject]
    private ISnackbar Snackbar { get; set; } = default!;

    [Parameter]
    public bool IsEditMode { get; set; }

    [Parameter]
    public CategoryCreateOrUpdateDto Model { get; set; } = new();

    private MudForm _form = default!;
    private bool _isValid;
    private bool _isSaving;

    private void Cancel()
    {
        MudDialog.Cancel();
    }

    private async Task Submit()
    {
        await _form.ValidateAsync();
        if (!_isValid) return;

        _isSaving = true;
        try
        {
            if (IsEditMode)
            {
                var success = await CategoryService.UpdateCategoryAsync(Model);
                if (success)
                {
                    Snackbar.Add("카테고리가 성공적으로 수정되었습니다.", Severity.Success);
                    MudDialog.Close(DialogResult.Ok(true));
                }
            }
            else
            {
                var newId = await CategoryService.CreateCategoryAsync(Model);
                Snackbar.Add($"신규 카테고리(ID: {newId})가 성공적으로 등록되었습니다.", Severity.Success);
                MudDialog.Close(DialogResult.Ok(true));
            }
        }
        catch (InvalidOperationException ex)
        {
            Snackbar.Add(ex.Message, Severity.Warning);
        }
        catch (Exception ex)
        {
            Snackbar.Add($"처리 중 오류가 발생했습니다: {ex.Message}", Severity.Error);
        }
        finally
        {
            _isSaving = false;
        }
    }
}
