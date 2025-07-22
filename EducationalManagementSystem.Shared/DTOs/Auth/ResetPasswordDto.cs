using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Auth
{
    public class ResetPasswordDto
    {
        [Required]
        public string EmailOrPhone { get; set; } = string.Empty;

        [Required]
        public string Otp { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; } = string.Empty;
    }
}
