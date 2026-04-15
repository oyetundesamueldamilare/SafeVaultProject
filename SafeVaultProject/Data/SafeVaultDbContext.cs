// Data/SafeVaultContext.cs
using Microsoft.EntityFrameworkCore;
using SafeVaultProject.Models;
using SkiaSharp;

namespace SafeVaultProject.Data
{
 

    public class SafeVaultContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public SafeVaultContext(DbContextOptions<SafeVaultContext> options) : base(options) { }

        // Example of a secure parameterized query (Step 3)
        // SafeVaultContext.cs
        public List<User> GetUserByCredentials(string username, string email)
        {
            // Secure parameterized query
            return Users
                .FromSqlInterpolated($"SELECT * FROM Users WHERE Username = {username} AND Email = {email}")
                .ToList();
        }
    }
}
