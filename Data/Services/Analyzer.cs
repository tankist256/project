using System.Text.RegularExpressions;
using IncidentAnalyzerAvalonia.Models;

namespace IncidentAnalyzerAvalonia.Services;

public static class Analyzer
{
    private static readonly Regex IpRegex =
        new(@"\b(?:\d{1,3}\.){3}\d{1,3}\b", RegexOptions.Compiled);

    private static readonly string[] ErrorPatterns =
    {
        "error", "critical", "fatal", "exception", "panic", "segfault", "denied", "refused"
    };

    private static readonly string[] FailedLoginPatterns =
    {
        "failed password", "authentication failed", "invalid user", "login failed", "access denied"
    };

    public static AnalysisResult Analyze(string content)
    {
        var result = new AnalysisResult();

        if (string.IsNullOrWhiteSpace(content))
            return result;

        var lines = content
            .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();

        result.TotalLines = lines.Count;

        var failedIpCount = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var errorCountByLine = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var line in lines)
        {
            if (IsError(line))
            {
                result.TotalErrors++;
                errorCountByLine[line] = errorCountByLine.GetValueOrDefault(line, 0) + 1;
            }

            if (IsFailedLogin(line))
            {
                var ip = ExtractIp(line);
                failedIpCount[ip] = failedIpCount.GetValueOrDefault(ip, 0) + 1;
            }
        }

        foreach (var kv in failedIpCount.OrderByDescending(x => x.Value))
        {
            if (kv.Value >= 3)
            {
                result.SuspiciousIps.Add(new SuspiciousIp
                {
                    Ip = kv.Key,
                    Attempts = kv.Value,
                    Reason = "possible brute-force"
                });
            }
        }

        result.TopErrorLines = errorCountByLine
            .OrderByDescending(x => x.Value)
            .Take(5)
            .Select(x => x.Key)
            .ToList();

        result.Severity = CalculateSeverity(
            result.TotalErrors,
            result.SuspiciousIps.Count,
            result.SuspiciousIps.Sum(x => x.Attempts)
        );

        result.Recommendations = GenerateRecommendations(result.TotalErrors, result.SuspiciousIps);

        return result;
    }

    private static bool IsError(string line)
    {
        string lower = line.ToLowerInvariant();
        return ErrorPatterns.Any(lower.Contains);
    }

    private static bool IsFailedLogin(string line)
    {
        string lower = line.ToLowerInvariant();
        return FailedLoginPatterns.Any(lower.Contains);
    }

    private static string ExtractIp(string line)
    {
        var match = IpRegex.Match(line);
        return match.Success ? match.Value : "unknown";
    }

    private static string CalculateSeverity(int totalErrors, int suspiciousIpCount, int bruteForceHits)
    {
        int score = 0;
        score += Math.Min(totalErrors / 5, 5);
        score += Math.Min(suspiciousIpCount * 2, 6);
        score += Math.Min(bruteForceHits / 3, 6);

        if (score >= 10) return "critical";
        if (score >= 6) return "high";
        if (score >= 3) return "medium";
        return "low";
    }

    private static List<string> GenerateRecommendations(int totalErrors, List<SuspiciousIp> suspiciousIps)
    {
        var rec = new List<string>();

        if (suspiciousIps.Count > 0)
        {
            rec.Add("Block or rate-limit suspicious IPs.");
            rec.Add("Review authentication logs for repeated failed logins.");
            rec.Add("Consider Fail2Ban or equivalent protection.");
        }

        if (totalErrors > 10)
        {
            rec.Add("Investigate recurring application or system errors.");
            rec.Add("Set up centralized logging and alerting.");
        }

        if (rec.Count == 0)
            rec.Add("No major threats detected. Continue monitoring.");

        return rec;
    }
}