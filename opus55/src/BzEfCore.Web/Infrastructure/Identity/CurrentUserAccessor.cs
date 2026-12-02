using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.Circuits;

namespace BzEfCore.Web.Infrastructure.Identity;

/// <summary>현재 사용자 정보 접근자 (감사 컬럼, 알림 발신자 등에서 사용)</summary>
public interface ICurrentUserAccessor
{
    ClaimsPrincipal User { get; }
    /// <summary>로그인 사용자명. 비인증(시드/백그라운드) 컨텍스트는 "system"</summary>
    string UserName { get; }
}

/// <summary>
/// Blazor Server 에서는 Circuit(WebSocket) 동안 HttpContext 가 신뢰할 수 없으므로,
/// <see cref="UserCircuitHandler"/> 가 Circuit 의 인증 상태를 주입하고, SSR 요청은 HttpContext 를 사용한다.
/// (Microsoft 공식 문서의 "Circuit 활동 처리기로 사용자 전달" 패턴)
/// </summary>
public sealed class CurrentUserAccessor(IHttpContextAccessor httpContextAccessor) : ICurrentUserAccessor
{
    private ClaimsPrincipal? _circuitUser;

    public void SetCircuitUser(ClaimsPrincipal user) => _circuitUser = user;

    public ClaimsPrincipal User =>
        _circuitUser ?? httpContextAccessor.HttpContext?.User ?? new ClaimsPrincipal(new ClaimsIdentity());

    public string UserName => User.Identity is { IsAuthenticated: true, Name: { Length: > 0 } name } ? name : "system";
}

/// <summary>Circuit 의 인증 상태를 <see cref="CurrentUserAccessor"/> 에 동기화하는 CircuitHandler</summary>
public sealed class UserCircuitHandler(
    AuthenticationStateProvider authenticationStateProvider,
    CurrentUserAccessor currentUserAccessor) : CircuitHandler, IDisposable
{
    public override Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        authenticationStateProvider.AuthenticationStateChanged += OnAuthenticationChanged;
        return base.OnCircuitOpenedAsync(circuit, cancellationToken);
    }

    public override async Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        var state = await authenticationStateProvider.GetAuthenticationStateAsync();
        currentUserAccessor.SetCircuitUser(state.User);
    }

    private void OnAuthenticationChanged(Task<AuthenticationState> task)
    {
        _ = UpdateAsync(task);

        async Task UpdateAsync(Task<AuthenticationState> stateTask)
        {
            try
            {
                var state = await stateTask;
                currentUserAccessor.SetCircuitUser(state.User);
            }
            catch
            {
                // 인증 상태 갱신 실패 시 기존 사용자 유지
            }
        }
    }

    public void Dispose() => authenticationStateProvider.AuthenticationStateChanged -= OnAuthenticationChanged;
}
