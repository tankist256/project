namespace IncidentAnalyzerAvalonia.Models;

public sealed class AnalysisResult
{
    public int TotalLines { get; set; }
    public int TotalErrors { get; set; }
    public string Severity { get; set; } = "low";
    public List<SuspiciousIp> SuspiciousIps { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
    public List<string> TopErrorLines { get; set; } = new();
}