using Avalonia.Controls;
using Avalonia.Platform.Storage;
using IncidentAnalyzerAvalonia.Views;

namespace IncidentAnalyzerAvalonia.Services;

public sealed class FileDialogService : IFileDialogService
{
    public async Task<string?> OpenTextFileAsync()
    {
        var mainWindow = GetActiveWindow();
        if (mainWindow is null)
            return null;

        var files = await mainWindow.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open log file",
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("Text and log files")
                {
                    Patterns = ["*.txt", "*.log"]
                }
            ]
        });

        var file = files.FirstOrDefault();
        if (file is null)
            return null;

        await using var stream = await file.OpenReadAsync();
        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync();
    }

    private static Window? GetActiveWindow()
    {
        return Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
            ? desktop.Windows.FirstOrDefault(x => x.IsActive) ?? desktop.MainWindow
            : null;
    }
}