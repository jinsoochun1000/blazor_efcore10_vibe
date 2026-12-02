using Microsoft.AspNetCore.Components;
using MudBlazor;
using CleanBlazorEfCore.Web.Themes;

namespace CleanBlazorEfCore.Web.Components.Layout;

public partial class MainLayout : LayoutComponentBase
{
    private readonly MudTheme _theme = AppTheme.CreateTheme();
    private bool _drawerOpen = true;
    private bool _isDarkMode = false;

    private void ToggleDrawer()
    {
        _drawerOpen = !_drawerOpen;
    }

    private void ToggleDarkMode()
    {
        _isDarkMode = !_isDarkMode;
    }
}
