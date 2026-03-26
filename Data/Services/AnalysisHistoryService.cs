using IncidentAnalyzerAvalonia.Data;
using IncidentAnalyzerAvalonia.Entities;
using IncidentAnalyzerAvalonia.Models;
using Microsoft.EntityFrameworkCore;

namespace IncidentAnalyzerAvalonia.Services;

public sealed class AnalysisHistoryService : IAnalysisHistoryService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public AnalysisHistoryService(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task SaveAsync(int userId, AnalysisResult result, string rawLog)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var entity = new AnalysisRecord
        {
            UserId = userId,
            TotalLines = result.TotalLines,
            TotalErrors = result.TotalErrors,
            Severity = result.Severity,
            SuspiciousIpCount = result.SuspiciousIps.Count,
            RawLogPreview = rawLog.Length > 2000 ? rawLog[..2000] : rawLog,
            CreatedAtUtc = DateTime.UtcNow
        };

        db.AnalysisRecords.Add(entity);
        await db.SaveChangesAsync();
    }

    public async Task<List<AnalysisRecord>> GetForUserAsync(int userId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        return await db.AnalysisRecords
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.Id)
            .ToListAsync();
    }
}