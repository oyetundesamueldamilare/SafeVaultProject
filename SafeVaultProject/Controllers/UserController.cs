using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SafeVaultProject.Data;
using SafeVaultProject.Models;


namespace SafeVaultProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly SafeVaultContext _context;
        private readonly PasswordHasher<User> _hasher = new();


        public UserController(SafeVaultContext context)
        {
            _context = context;
        }

        // 📝 Register new user
        [HttpPost("register")]
        public IActionResult Register([FromBody] User user, string password, string role = "user")
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            user.Username = InputSanitizer.Sanitize(user.Username);
            user.Email = InputSanitizer.Sanitize(user.Email);

            // Hash password securely
            user.PasswordHash = _hasher.HashPassword(user, password);
            user.Role = role;

            _context.Users.Add(user);
            _context.SaveChanges();
            return Ok("User registered securely");
        }

        // 🔑 Login user
        [HttpPost("login")]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            if (user == null) return Unauthorized("Invalid credentials");

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (result == PasswordVerificationResult.Success)
            {
                // In production, issue JWT or cookie here
                return Ok($"Welcome {user.Username}, Role: {user.Role}");
            }

            return Unauthorized("Invalid credentials");
        }

        // 🛡️ Role-based authorization example
        [Authorize(Roles = "admin")]
        [HttpGet("admin-dashboard")]
        public IActionResult AdminDashboard()
        {
            return Ok("Welcome to the Admin Dashboard!");
        }

        // 👤 Normal user endpoint
        [Authorize(Roles = "user,admin")]
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            return Ok("This is your user profile.");
        }
    }
}