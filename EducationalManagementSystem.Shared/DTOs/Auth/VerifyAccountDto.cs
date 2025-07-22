using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Auth
{
    public class VerifyAccountDto
    {
        [Required]
        public string EmailOrPhone { get; set; } = string.Empty;

        [Required]
        public string Otp { get; set; } = string.Empty;
    }
}
