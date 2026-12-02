using CleanBlazorEfCore.Application.DTOs.Categories;
using CleanBlazorEfCore.Application.DTOs.Products;
using CleanBlazorEfCore.Application.Interfaces;
using CleanBlazorEfCore.Domain.Enums;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace CleanBlazorEfCore.Web.Components.Dialogs;

public partial class ProductDialog : ComponentBase
{
    [CascadingParameter]
    private IMudDialogInstance MudDialog { get; set; } = default!;

    [Inject]
    private IProductService ProductService { get; set; } = default!;

    [Inject]
    private ISnackbar Snackbar { get; set; } = default!;

    [Parameter]
    public bool IsEditMode { get; set; }

    [Parameter]
    public ProductUpdateDto Model { get; set; } = new();

    [Parameter]
    public IReadOnlyList<CategoryOptionDto> CategoryOptions { get; set; } = [];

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
                var success = await ProductService.UpdateProductAsync(Model);
                if (success)
                {
                    Snackbar.Add("상품 정보가 성공적으로 수정되었습니다.", Severity.Success);
                    MudDialog.Close(DialogResult.Ok(true));
                }
                else
                {
                    Snackbar.Add("상품 정보를 찾을 수 없습니다.", Severity.Error);
                }
            }
            else
            {
                var newId = await ProductService.CreateProductAsync(Model);
                Snackbar.Add($"신규 상품(ID: {newId})이 성공적으로 등록되었습니다.", Severity.Success);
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
