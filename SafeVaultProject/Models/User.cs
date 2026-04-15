using System.ComponentModel.DataAnnotations;

namespace SafeVaultProject.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }   // Primary key

        [Required(ErrorMessage = "Username is required")]
        [StringLength(100, ErrorMessage = "Username too long")]
        [RegularExpression("^[a-zA-Z0-9]*$", ErrorMessage = "Only alphanumeric allowed")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        // 🔑 Secure password storage
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // 🛡️ Role-based authorization
        [Required]
        [StringLength(50)]
        public string Role { get; set; } = "user"; // default role
    }
}