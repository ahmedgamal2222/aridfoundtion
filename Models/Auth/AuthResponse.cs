// In AuthResponse.cs
namespace ARID_Foundation_API.Models.Auth
{
    public class AuthResponse
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public IList<string> Roles { get; set; }  // Changed from string to IList<string>
        public string Token { get; set; }
        public string UserId { get; set; } // ← أضف هذا

    }
}