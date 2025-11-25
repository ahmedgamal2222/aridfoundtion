// In RegisterModel.cs
using System.ComponentModel.DataAnnotations;

namespace ARID_Foundation_API.Models.Auth
{
    public class RegisterModel
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Role { get; set; } = "Admin";
    }
}