using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Auth
{
    public class VerifyPhoneNumberDto
    {
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string Otp { get; set; } = string.Empty;
    }
}
