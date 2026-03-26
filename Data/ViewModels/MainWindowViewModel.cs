using System.Collections.ObjectModel;
using IncidentAnalyzerAvalonia.Entities;
using IncidentAnalyzerAvalonia.Infrastructure;
using IncidentAnalyzerAvalonia.Models;
using IncidentAnalyzerAvalonia.Services;

namespace IncidentAnalyzerAvalonia.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    private readonly User _currentUser;
    private readonly IAnalysisHistoryService _historyService;
    private readonly IFileDialogService _fileDialogService;
    private readonly IThemeService _themeService;

    private string _logs = "";
    private string _severity = "low";
    private int _totalLines;
    private int _totalErrors;
    private string _recommendationsText = "";
    private string _topErrorsText = "";
    private bool _busy;

    public string CurrentUsername => _currentUser.Username;

    public string Logs
    {
        get => _logs;
        set => SetProperty(ref _logs, value);
    }

    public string Severity
    {
        get => _severity;
        set => SetProperty(ref _severity, value);
    }

    public int TotalLines
    {
        get => _totalLines;
        set => SetProperty(ref _totalLines, value);
    }

    public int TotalErrors
    {
        get => _totalErrors;
        set => SetProperty(ref _totalErrors, value);
    }

    public string RecommendationsText
    {
        get => _recommendationsText;
        set => SetProperty(ref _recommendationsText, value);
    }

    public string TopErrorsText
    {
        get => _topErrorsText;
        set => SetProperty(ref _topErrorsText, value);
    }

    public bool Busy
    {
        get => _busy;
        set => SetProperty(ref _busy, value);
    }

    public string ThemeLabel => _themeService.IsDark ? "Dark" : "Light";

    public ObservableCollection<SuspiciousIp> SuspiciousIps { get; } = new();
    public ObservableCollection<HistoryItemViewModel> HistoryItems { get; } = new();

    public RelayCommand AnalyzeCommand { get; }
    public RelayCommand ClearCommand { get; }
    public RelayCommand OpenFileCommand { get; }
    public RelayCommand ToggleThemeCommand { get; }

    public MainWindowViewModel(
        User user,
        IAnalysisHistoryService historyService,
        IFileDialogService fileDialogService,
        IThemeService themeService)
    {
        _currentUser = user;
        _historyService = historyService;
        _fileDialogService = fileDialogService;
        _themeService = themeService;

        AnalyzeCommand = new RelayCommand(() => _ = AnalyzeAndSaveAsync(), () => !Busy);
        ClearCommand = new RelayCommand(Clear, () => !Busy);
        OpenFileCommand = new RelayCommand(() => _ = OpenFileAsync(), () => !Busy);
        ToggleThemeCommand = new RelayCommand(ToggleTheme);

        _ = LoadHistoryAsync();
    }

    private async Task OpenFileAsync()
    {
        Busy = true;
        RefreshCommands();

        try
        {
            var text = await _fileDialogService.OpenTextFileAsync();
            if (text is not null)
                Logs = text;
        }
        finally
        {
            Busy = false;
            RefreshCommands();
        }
    }

    private async Task AnalyzeAndSaveAsync()
    {
        Busy = true;
        RefreshCommands();

        try
        {
            AnalysisResult result = Analyzer.Analyze(Logs);

            TotalLines = result.TotalLines;
            TotalErrors = result.TotalErrors;
            Severity = result.Severity;

            SuspiciousIps.Clear();
            foreach (var ip in result.SuspiciousIps)
                SuspiciousIps.Add(ip);

            RecommendationsText = string.Join(Environment.NewLine, result.Recommendations);
            TopErrorsText = string.Join(
                Environment.NewLine + "------------------------------------------------------------" + Environment.NewLine,
                result.TopErrorLines
            );

            await _historyService.SaveAsync(_currentUser.Id, result, Logs);
            await LoadHistoryAsync();
        }
        finally
        {
            Busy = false;
            RefreshCommands();
        }
    }

    private async Task LoadHistoryAsync()
    {
        HistoryItems.Clear();

        var records = await _historyService.GetForUserAsync(_currentUser.Id);
        foreach (var item in records)
        {
            HistoryItems.Add(new HistoryItemViewModel
            {
                CreatedAt = item.CreatedAtUtc.ToString("u"),
                Severity = item.Severity,
                TotalErrors = item.TotalErrors,
                TotalLines = item.TotalLines,
                SuspiciousIpCount = item.SuspiciousIpCount
            });
        }
    }

    private void Clear()
    {
        Logs = "";
        Severity = "low";
        TotalLines = 0;
        TotalErrors = 0;
        RecommendationsText = "";
        TopErrorsText = "";
        SuspiciousIps.Clear();
    }

    private void ToggleTheme()
    {
        _themeService.Toggle();
        RaiseThemeChanged();
    }

    private void RaiseThemeChanged()
    {
        OnThemeLabelChanged();
    }

    private void OnThemeLabelChanged()
    {
        PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(nameof(ThemeLabel)));
    }

    private void RefreshCommands()
    {
        AnalyzeCommand.RaiseCanExecuteChanged();
        ClearCommand.RaiseCanExecuteChanged();
        OpenFileCommand.RaiseCanExecuteChanged();
    }

    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
}