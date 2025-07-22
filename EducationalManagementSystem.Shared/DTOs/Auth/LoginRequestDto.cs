using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Auth
{
    public class LoginRequestDto
    {
        [Required]
        public string EmailOrPhone { get; set; } = string.Empty;

        // Password is now optional
        public string? Password { get; set; }

        // New optional field for OTP
        public string? Otp { get; set; }
    }
}
