using ARID.Models;
using ARID_Foundation_API.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ARID_Foundation_MVC.Services
{
    public interface IAuthService
    {
        Task<(bool Success, string Error)> LoginAsync(string username, string password, bool rememberMe);
        Task<(bool Success, string Error)> RegisterAsync(string username, string email, string password, string firstName, string lastName);
        Task LogoutAsync();
        Task CreateAdminUserIfNotExistsAsync();
        Task<User> GetCurrentUserAsync();
    }

    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ILogger<AuthService> _logger;
        private readonly ApplicationDbContext _context;

        public AuthService(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            ILogger<AuthService> logger,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _context = context;
        }

        public async Task<(bool Success, string Error)> LoginAsync(string username, string password, bool rememberMe)
        {
            try
            {
                var user = await _userManager.FindByNameAsync(username);
                if (user == null)
                {
                    return (false, "Invalid username or password");
                }

                var result = await _signInManager.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    // تحديث وقت آخر تسجيل دخول
                    user.LastLogin = DateTime.UtcNow;
                    await _userManager.UpdateAsync(user);

                    _logger.LogInformation("User {Username} logged in successfully.", username);
                    return (true, null);
                }
                else if (result.IsLockedOut)
                {
                    _logger.LogWarning("User account {Username} locked out.", username);
                    return (false, "This account has been locked out, please try again later.");
                }
                else
                {
                    return (false, "Invalid username or password");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for user {Username}", username);
                return (false, "An error occurred during login. Please try again.");
            }
        }

        public async Task<(bool Success, string Error)> RegisterAsync(string username, string email, string password, string firstName, string lastName)
        {
            try
            {
                // التحقق من إذا كان المستخدم موجود بالفعل
                var existingUser = await _userManager.FindByNameAsync(username);
                if (existingUser != null)
                {
                    return (false, "Username already exists");
                }

                existingUser = await _userManager.FindByEmailAsync(email);
                if (existingUser != null)
                {
                    return (false, "Email already exists");
                }

                var user = new User
                {
                    UserName = username,
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    // إضافة دور المستخدم العادي
                    await _userManager.AddToRoleAsync(user, "User");

                    _logger.LogInformation("User {Username} registered successfully.", username);
                    return (true, null);
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogWarning("User registration failed for {Username}: {Errors}", username, errors);
                    return (false, errors);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for user {Username}", username);
                return (false, "An error occurred during registration. Please try again.");
            }
        }

        public async Task LogoutAsync()
        {
            try
            {
                await _signInManager.SignOutAsync();
                _logger.LogInformation("User logged out successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                throw;
            }
        }

        public async Task CreateAdminUserIfNotExistsAsync()
        {
            try
            {
                var adminEmail = "admin@arid.foundation";
                var adminUsername = "admin";
                var adminPassword = "Admin@1234";

                var adminUser = await _userManager.FindByEmailAsync(adminEmail);
                if (adminUser == null)
                {
                    adminUser = new User
                    {
                        UserName = adminUsername,
                        Email = adminEmail,
                        FirstName = "Admin",
                        LastName = "User",
                        CreatedAt = DateTime.UtcNow,
                        EmailConfirmed = true
                    };

                    var result = await _userManager.CreateAsync(adminUser, adminPassword);
                    if (result.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(adminUser, "Admin");
                        _logger.LogInformation("Admin user created successfully.");
                    }
                    else
                    {
                        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                        _logger.LogError("Failed to create admin user: {Errors}", errors);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating admin user");
            }
        }

        public async Task<User> GetCurrentUserAsync()
        {
            try
            {
                var user = await _userManager.GetUserAsync(_signInManager.Context.User);
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting current user");
                return null;
            }
        }

        public async Task<bool> IsUserInRoleAsync(string role)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (user == null) return false;

                return await _userManager.IsInRoleAsync(user, role);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking user role");
                return false;
            }
        }

        public async Task<List<string>> GetUserRolesAsync(string username)
        {
            try
            {
                var user = await _userManager.FindByNameAsync(username);
                if (user == null) return new List<string>();

                var roles = await _userManager.GetRolesAsync(user);
                return roles.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user roles for {Username}", username);
                return new List<string>();
            }
        }
    }
}