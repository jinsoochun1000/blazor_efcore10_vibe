using BlazorEfCoreTutorial.Domain.Enums;
using BlazorEfCoreTutorial.Services.DTOs;
using BlazorEfCoreTutorial.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorEfCoreTutorial.Components.Pages.Products;

public partial class ProductDialog : ComponentBase
{
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;

    [Parameter] public bool IsEditMode { get; set; }
    [Parameter] public long ProductId { get; set; }
    [Parameter] public ProductCreateUpdateDto Model { get; set; } = new();
    [Parameter] public byte[] RowVersion { get; set; } = [];

    [Inject] private IProductService ProductService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;

    private MudForm? _form;
    private bool _isFormValid;
    private bool _isSaving;

    private void Cancel() => MudDialog.Cancel();

    private async Task SubmitAsync()
    {
        if (_form == null) return;
        await _form.ValidateAsync();
        if (!_form.IsValid) return;

        _isSaving = true;
        try
        {
            if (IsEditMode)
            {
                await ProductService.UpdateProductAsync(ProductId, Model, RowVersion);
                Snackbar.Add("상품 정보가 성공적으로 수정되었습니다.", Severity.Success);
            }
            else
            {
                await ProductService.CreateProductAsync(Model);
                Snackbar.Add("신규 상품이 등록되었습니다.", Severity.Success);
            }
            MudDialog.Close(DialogResult.Ok(true));
        }
        catch (Exception ex)
        {
            Snackbar.Add(ex.Message, Severity.Error);
        }
        finally
        {
            _isSaving = false;
        }
    }
}
