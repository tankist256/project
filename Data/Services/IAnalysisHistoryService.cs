using IncidentAnalyzerAvalonia.Entities;
using IncidentAnalyzerAvalonia.Models;

namespace IncidentAnalyzerAvalonia.Services;

public interface IAnalysisHistoryService
{
    Task SaveAsync(int userId, AnalysisResult result, string rawLog);
    Task<List<AnalysisRecord>> GetForUserAsync(int userId);
}