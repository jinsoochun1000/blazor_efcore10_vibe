using CleanBlazorEfCore.Application.DTOs.Customers;
using CleanBlazorEfCore.Application.Interfaces;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace CleanBlazorEfCore.Web.Components.Dialogs;

public partial class CustomerDialog : ComponentBase
{
    [CascadingParameter]
    private IMudDialogInstance MudDialog { get; set; } = null!;

    [Inject]
    private ICustomerService CustomerService { get; set; } = null!;

    [Inject]
    private ISnackbar Snackbar { get; set; } = null!;

    [Parameter]
    public CustomerDto? Customer { get; set; }

    private MudForm _form = null!;
    private bool _isFormValid;
    private bool _saving;

    private CustomerFormModel _model = new();
    private string _password = string.Empty;

    private bool IsEdit => Customer != null;

    protected override void OnInitialized()
    {
        if (Customer != null)
        {
            _model.CustId = Customer.CustId;
            _model.CustNm = Customer.CustNm;
        }
    }

    private void Cancel()
    {
        MudDialog.Cancel();
    }

    private async Task Submit()
    {
        await _form.ValidateAsync();
        if (!_form.IsValid) return;

        _saving = true;

        try
        {
            if (IsEdit)
            {
                var updateDto = new CustomerUpdateDto
                {
                    CustId = _model.CustId,
                    CustNm = _model.CustNm,
                    NewPassword = string.IsNullOrWhiteSpace(_password) ? null : _password
                };

                var success = await CustomerService.UpdateCustomerAsync(updateDto);
                if (success)
                {
                    Snackbar.Add($"고객 [{_model.CustNm}] 정보가 성공적으로 수정되었습니다.", Severity.Success);
                    MudDialog.Close(DialogResult.Ok(true));
                }
                else
                {
                    Snackbar.Add("고객 정보를 수정하지 못했습니다. 고객을 찾을 수 없습니다.", Severity.Warning);
                }
            }
            else
            {
                var createDto = new CustomerCreateDto
                {
                    CustId = _model.CustId,
                    CustNm = _model.CustNm,
                    Password = _password
                };

                var id = await CustomerService.CreateCustomerAsync(createDto);
                Snackbar.Add($"고객 [{id}]이 성공적으로 등록되었습니다.", Severity.Success);
                MudDialog.Close(DialogResult.Ok(true));
            }
        }
        catch (InvalidOperationException ex)
        {
            Snackbar.Add(ex.Message, Severity.Warning);
        }
        catch (Exception ex)
        {
            Snackbar.Add($"저장 중 오류가 발생했습니다: {ex.Message}", Severity.Error);
        }
        finally
        {
            _saving = false;
        }
    }

    private sealed class CustomerFormModel
    {
        public string CustId { get; set; } = string.Empty;
        public string CustNm { get; set; } = string.Empty;
    }
}
