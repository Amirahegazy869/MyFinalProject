using System.ComponentModel.DataAnnotations;

namespace MyFinalProject.Contract
{
    public class RegisterRequest
    {
        [Required, StringLength(150, MinimumLength = 3)]
        public string FullName { get; set; } = string.Empty;

        [Required, StringLength(20, MinimumLength = 8)]
        [RegularExpression(@"^\+?[0-9]+$", ErrorMessage = "Phone must contain digits only.")]
        public string Phone { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 8)]
        public string Password { get; set; } = string.Empty;
    }
    public class LoginRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class AuthResponse
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public string Role { get; set; } = string.Empty;
        public int? PatientId { get; set; }
    }

}
