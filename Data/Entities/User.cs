namespace IncidentAnalyzerAvalonia.Entities;

public sealed class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string PasswordSalt { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; }

    public List<AnalysisRecord> AnalysisRecords { get; set; } = new();
}