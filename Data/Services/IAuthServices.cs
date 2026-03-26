using IncidentAnalyzerAvalonia.Entities;

namespace IncidentAnalyzerAvalonia.Services;

public interface IAuthService
{
    Task<(bool Ok, string Message)> RegisterAsync(string username, string password);
    Task<(User? User, string Message)> LoginAsync(string username, string password);
}