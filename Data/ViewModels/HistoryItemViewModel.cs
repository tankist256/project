namespace IncidentAnalyzerAvalonia.ViewModels;

public sealed class HistoryItemViewModel
{
    public string CreatedAt { get; set; } = "";
    public string Severity { get; set; } = "";
    public int TotalErrors { get; set; }
    public int TotalLines { get; set; }
    public int SuspiciousIpCount { get; set; }

    public string Summary =>
        $"{CreatedAt} | severity={Severity} | errors={TotalErrors} | lines={TotalLines} | suspicious_ips={SuspiciousIpCount}";
}