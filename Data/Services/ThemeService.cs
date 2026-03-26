using Avalonia;
using Avalonia.Styling;

namespace IncidentAnalyzerAvalonia.Services;

public sealed class ThemeService : IThemeService
{
    public bool IsDark => Application.Current?.RequestedThemeVariant == ThemeVariant.Dark;

    public void SetDark()
    {
        if (Application.Current is not null)
            Application.Current.RequestedThemeVariant = ThemeVariant.Dark;
    }

    public void SetLight()
    {
        if (Application.Current is not null)
            Application.Current.RequestedThemeVariant = ThemeVariant.Light;
    }

    public void Toggle()
    {
        if (IsDark) SetLight();
        else SetDark();
    }
}