using MudBlazor;

namespace CleanBlazorEfCore.Web.Themes;

public static class AppTheme
{
    public static MudTheme CreateTheme() => new()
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
            Primary = "#1E40AF",
            Secondary = "#0D9488",
            AppbarBackground = "#1E293B",
            AppbarText = "#FFFFFF",
            Background = "#F8FAFC",
            Surface = "#FFFFFF",
            TextPrimary = "#1A1A1A",
            TextSecondary = "#4A4A4A"
        },
        PaletteDark = new PaletteDark
        {
            Primary = "#3B82F6",
            Secondary = "#14B8A6",
            AppbarBackground = "#0F172A",
            AppbarText = "#EDEDED",
            Background = "#0B0F19",
            Surface = "#111827",
            TextPrimary = "#EDEDED",
            TextSecondary = "#94A3B8"
        }
    };
}
