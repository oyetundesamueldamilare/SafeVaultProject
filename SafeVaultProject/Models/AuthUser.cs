// Models/AuthUser.cs
using System.ComponentModel.DataAnnotations;

public class AuthUser
{
    [Required]
    public string Username { get; set; }

    [Required]
    public string PasswordHash { get; set; }

    public string Role { get; set; } = "user"; // default role
}