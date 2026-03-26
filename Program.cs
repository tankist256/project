using Avalonia;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using IncidentAnalyzerAvalonia.Data;
using IncidentAnalyzerAvalonia.Services;
using IncidentAnalyzerAvalonia.ViewModels;
using IncidentAnalyzerAvalonia.Views;
using Microsoft.EntityFrameworkCore;

namespace IncidentAnalyzerAvalonia;

internal static class Program
{
    public static IHost AppHost { get; private set; } = null!;

    [STAThread]
    public static void Main(string[] args)
    {
        AppHost = Host.CreateDefaultBuilder(args)
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
            })
            .ConfigureServices((_, services) =>
            {
                services.AddDbContextFactory<AppDbContext>(options =>
                    options.UseSqlite("Data Source=incident_analyzer.db"));

                services.AddSingleton<IThemeService, ThemeService>();
                services.AddSingleton<IFileDialogService, FileDialogService>();

                services.AddScoped<IAuthService, AuthService>();
                services.AddScoped<IAnalysisHistoryService, AnalysisHistoryService>();

                services.AddSingleton<LoginWindow>();
                services.AddTransient<MainWindow>();
            })
            .Build();

        ApplyMigrations();

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    private static void ApplyMigrations()
    {
        using var scope = AppHost.Services.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
        using var db = factory.CreateDbContext();
        db.Database.Migrate();
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}