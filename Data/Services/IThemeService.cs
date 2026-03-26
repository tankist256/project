namespace IncidentAnalyzerAvalonia.Services;

public interface IThemeService
{
    bool IsDark { get; }
    void SetDark();
    void SetLight();
    void Toggle();
}