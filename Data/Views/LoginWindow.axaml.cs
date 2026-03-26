using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;
using IncidentAnalyzerAvalonia.ViewModels;

namespace IncidentAnalyzerAvalonia.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();

        var auth = Program.AppHost.Services.GetRequiredService<Services.IAuthService>();

        DataContext = new LoginViewModel(
            auth,
            user => ActivatorUtilities.CreateInstance<MainWindowViewModel>(Program.AppHost.Services, user),
            vm =>
            {
                var win = ActivatorUtilities.CreateInstance<MainWindow>(Program.AppHost.Services);
                win.DataContext = vm;
                win.Show();
                Close();
            });
    }
}