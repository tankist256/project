using IncidentAnalyzerAvalonia.Entities;
using IncidentAnalyzerAvalonia.Infrastructure;
using IncidentAnalyzerAvalonia.Services;

namespace IncidentAnalyzerAvalonia.ViewModels;

public sealed class LoginViewModel : ViewModelBase
{
    private readonly IAuthService _authService;
    private readonly Func<User, MainWindowViewModel> _mainVmFactory;
    private readonly Action<MainWindowViewModel> _openMainWindow;

    private string _username = "";
    private string _password = "";
    private string _status = "";
    private bool _busy;

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public bool Busy
    {
        get => _busy;
        set => SetProperty(ref _busy, value);
    }

    public RelayCommand LoginCommand { get; }
    public RelayCommand RegisterCommand { get; }

    public LoginViewModel(
        IAuthService authService,
        Func<User, MainWindowViewModel> mainVmFactory,
        Action<MainWindowViewModel> openMainWindow)
    {
        _authService = authService;
        _mainVmFactory = mainVmFactory;
        _openMainWindow = openMainWindow;

        LoginCommand = new RelayCommand(() => _ = LoginAsync(), () => !Busy);
        RegisterCommand = new RelayCommand(() => _ = RegisterAsync(), () => !Busy);
    }

    private async Task RegisterAsync()
    {
        Busy = true;
        LoginCommand.RaiseCanExecuteChanged();
        RegisterCommand.RaiseCanExecuteChanged();

        try
        {
            var result = await _authService.RegisterAsync(Username, Password);
            Status = result.Message;
        }
        finally
        {
            Busy = false;
            LoginCommand.RaiseCanExecuteChanged();
            RegisterCommand.RaiseCanExecuteChanged();
        }
    }

    private async Task LoginAsync()
    {
        Busy = true;
        LoginCommand.RaiseCanExecuteChanged();
        RegisterCommand.RaiseCanExecuteChanged();

        try
        {
            var result = await _authService.LoginAsync(Username, Password);
            Status = result.Message;

            if (result.User is null)
                return;

            var vm = _mainVmFactory(result.User);
            _openMainWindow(vm);
        }
        finally
        {
            Busy = false;
            LoginCommand.RaiseCanExecuteChanged();
            RegisterCommand.RaiseCanExecuteChanged();
        }
    }
}