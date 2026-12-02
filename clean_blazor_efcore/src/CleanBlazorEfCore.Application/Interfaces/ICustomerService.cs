using CleanBlazorEfCore.Application.Common;
using CleanBlazorEfCore.Application.DTOs.Customers;

namespace CleanBlazorEfCore.Application.Interfaces;

/// <summary>
/// TB_CUST 고객 관리 서비스 인터페이스 (EF Core 10 전용)
/// </summary>
public interface ICustomerService
{
    /// <summary>
    /// 서버 사이드 페이징/정렬/검색 고객 목록 조회
    /// </summary>
    Task<PagedResult<CustomerDto>> GetPagedCustomersAsync(CustomerFilterDto filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// 고객 단건 조회
    /// </summary>
    Task<CustomerDto?> GetCustomerByIdAsync(string custId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 고객 ID 중복 확인
    /// </summary>
    Task<bool> ExistsCustomerAsync(string custId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 고객 신규 등록
    /// </summary>
    Task<string> CreateCustomerAsync(CustomerCreateDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// 고객 정보 수정
    /// </summary>
    Task<bool> UpdateCustomerAsync(CustomerUpdateDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// 고객 단건 삭제 (EF Core 10 ExecuteDeleteAsync)
    /// </summary>
    Task<bool> DeleteCustomerAsync(string custId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 고객 다건 일괄 삭제 (EF Core 10 ExecuteDeleteAsync)
    /// </summary>
    Task<int> BulkDeleteCustomersAsync(IEnumerable<string> custIds, CancellationToken cancellationToken = default);
}
