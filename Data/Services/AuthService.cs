using System.Security.Cryptography;
using System.Text;
using IncidentAnalyzerAvalonia.Data;
using IncidentAnalyzerAvalonia.Entities;
using Microsoft.EntityFrameworkCore;

namespace IncidentAnalyzerAvalonia.Services;

public sealed class AuthService : IAuthService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const int Iterations = 100_000;

    public AuthService(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<(bool Ok, string Message)> RegisterAsync(string username, string password)
    {
        username = username.Trim();

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return (false, "Username and password are required.");

        if (username.Length < 3)
            return (false, "Username must be at least 3 characters.");

        if (password.Length < 8)
            return (false, "Password must be at least 8 characters.");

        await using var db = await _dbFactory.CreateDbContextAsync();

        bool exists = await db.Users.AnyAsync(x => x.Username == username);
        if (exists)
            return (false, "User already exists.");

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            KeySize
        );

        var user = new User
        {
            Username = username,
            PasswordSalt = Convert.ToBase64String(salt),
            PasswordHash = Convert.ToBase64String(hash),
            CreatedAtUtc = DateTime.UtcNow
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return (true, "Registration successful.");
    }

    public async Task<(User? User, string Message)> LoginAsync(string username, string password)
    {
        username = username.Trim();

        await using var db = await _dbFactory.CreateDbContextAsync();
        var user = await db.Users.FirstOrDefaultAsync(x => x.Username == username);

        if (user is null)
            return (null, "Invalid username or password.");

        byte[] salt = Convert.FromBase64String(user.PasswordSalt);
        byte[] computedHash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            KeySize
        );

        bool ok = CryptographicOperations.FixedTimeEquals(
            computedHash,
            Convert.FromBase64String(user.PasswordHash)
        );

        return ok
            ? (user, "Login successful.")
            : (null, "Invalid username or password.");
    }
}