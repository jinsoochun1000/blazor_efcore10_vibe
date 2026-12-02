using BlazorEfCoreTutorial.Services.DTOs;
using BlazorEfCoreTutorial.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorEfCoreTutorial.Components.Pages.Orders;

public partial class OrderCreateDialog : ComponentBase
{
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;

    [Inject] private IOrderService OrderService { get; set; } = default!;
    [Inject] private IProductService ProductService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;

    public OrderCreateDto Model { get; set; } = new();

    private MudForm? _form;
    private bool _isFormValid;
    private bool _isSaving;

    private IReadOnlyList<ProductDto> _availableProducts = [];
    private long _selectedProductId;
    private int _addQuantity = 1;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            _availableProducts = await ProductService.GetActiveProductsForOrderAsync();
            if (_availableProducts.Count > 0)
            {
                _selectedProductId = _availableProducts[0].Id;
            }
        }
        catch (Exception ex)
        {
            Snackbar.Add($"판매 상품 목록 조회 실패: {ex.Message}", Severity.Error);
        }
    }

    private void AddItem()
    {
        var prod = _availableProducts.FirstOrDefault(p => p.Id == _selectedProductId);
        if (prod == null)
        {
            Snackbar.Add("상품을 선택해주세요.", Severity.Warning);
            return;
        }

        var existing = Model.Items.FirstOrDefault(i => i.ProductId == prod.Id);
        if (existing != null)
        {
            existing.Quantity += _addQuantity;
        }
        else
        {
            Model.Items.Add(new OrderItemCreateDto
            {
                ProductId = prod.Id,
                ProductName = prod.Name,
                UnitPrice = prod.Price,
                Quantity = _addQuantity
            });
        }

        _addQuantity = 1;
    }

    private void RemoveItem(OrderItemCreateDto item)
    {
        Model.Items.Remove(item);
    }

    private void Cancel() => MudDialog.Cancel();

    private async Task SubmitAsync()
    {
        if (_form == null) return;
        await _form.ValidateAsync();
        if (!_form.IsValid) return;

        if (Model.Items.Count == 0)
        {
            Snackbar.Add("주문할 상품을 최소 1개 이상 추가해야 합니다.", Severity.Warning);
            return;
        }

        _isSaving = true;
        try
        {
            var created = await OrderService.CreateOrderAsync(Model);
            Snackbar.Add($"주문이 성공적으로 접수되었습니다. (주문번호: {created.OrderNumber})", Severity.Success);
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
