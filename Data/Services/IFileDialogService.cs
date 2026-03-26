namespace IncidentAnalyzerAvalonia.Services;

public interface IFileDialogService
{
    Task<string?> OpenTextFileAsync();
}