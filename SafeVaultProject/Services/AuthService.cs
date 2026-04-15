// Services/AuthService.cs
using Microsoft.AspNetCore.Identity;
using SafeVaultProject.Data;

public class AuthService
{
    private readonly SafeVaultContext _context;
    private readonly PasswordHasher<AuthUser> _hasher = new();

    public AuthService(SafeVaultContext context)
    {
        _context = context;
    }

    public bool Register(string username, string password, string role = "user")
    {
        var user = new AuthUser
        {
            Username = username,
            PasswordHash = _hasher.HashPassword(null, password),
            Role = role
        };

        _context.Add(user);
        _context.SaveChanges();
        return true;
    }

    public bool Authenticate(string username, string password)
    {
        var user = _context.Set<AuthUser>().FirstOrDefault(u => u.Username == username);
        if (user == null) return false;

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Success;
    }
}