namespace IncidentAnalyzerAvalonia.Models;

public sealed class SuspiciousIp
{
    public string Ip { get; set; } = "";
    public int Attempts { get; set; }
    public string Reason { get; set; } = "";
}