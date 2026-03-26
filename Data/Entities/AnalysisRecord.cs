namespace IncidentAnalyzerAvalonia.Entities;

public sealed class AnalysisRecord
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int TotalLines { get; set; }
    public int TotalErrors { get; set; }
    public string Severity { get; set; } = "low";
    public int SuspiciousIpCount { get; set; }
    public string RawLogPreview { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; }
}