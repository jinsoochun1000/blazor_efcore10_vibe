using MudBlazor;

namespace BlazorEfCoreTutorial.Themes;

public static class AppTheme
{
    public static readonly MudTheme CustomTheme = new()
    {
        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = ["Pretendard Variable", "Pretendard", "Noto Sans KR", "Malgun Gothic", "sans-serif"],
                FontSize = "1rem",
                FontWeight = "400",
                LineHeight = "1.6",
                LetterSpacing = "-0.01em"
            },
            Body1 = new Body1Typography
            {
                FontSize = "1rem",
                FontWeight = "400",
                LineHeight = "1.7",
                LetterSpacing = "-0.01em"
            },
            Body2 = new Body2Typography
            {
                FontSize = "0.9375rem",
                FontWeight = "400",
                LineHeight = "1.6",
                LetterSpacing = "-0.01em"
            },
            H1 = new H1Typography { FontWeight = "700", LetterSpacing = "-0.02em" },
            H2 = new H2Typography { FontWeight = "700", LetterSpacing = "-0.02em" },
            H3 = new H3Typography { FontWeight = "600" },
            H4 = new H4Typography { FontWeight = "600" },
            H5 = new H5Typography { FontWeight = "600" },
            H6 = new H6Typography { FontWeight = "600" },
            Button = new ButtonTypography { FontWeight = "500", TextTransform = "none" }
        },
        PaletteLight = new PaletteLight
        {
            Primary = "#1E40AF",        // Deep Royal Blue
            Secondary = "#0D9488",      // Teal Cyan
            AppbarBackground = "#1E3A8A",
            AppbarText = "#FFFFFF",
            Background = "#F8FAFC",
            Surface = "#FFFFFF",
            DrawerBackground = "#FFFFFF",
            DrawerText = "#1A1A1A",
            TextPrimary = "#1A1A1A",
            TextSecondary = "#4A4A4A",
            ActionDefault = "#475569",
            Success = "#16A34A",
            Warning = "#D97706",
            Error = "#DC2626",
            Info = "#2563EB"
        },
        PaletteDark = new PaletteDark
        {
            Primary = "#60A5FA",
            Secondary = "#2DD4BF",
            AppbarBackground = "#0F172A",
            AppbarText = "#EDEDED",
            Background = "#0B0F17",
            Surface = "#111827",
            DrawerBackground = "#111827",
            DrawerText = "#EDEDED",
            TextPrimary = "#EDEDED",
            TextSecondary = "#94A3B8",
            ActionDefault = "#94A3B8",
            Success = "#22C55E",
            Warning = "#F59E0B",
            Error = "#EF4444",
            Info = "#38BDF8"
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "8px"
        }
    };
}
