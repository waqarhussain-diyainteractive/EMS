using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Auth
{
    public class RequestOtpDto
    {
        [Required]
        public string EmailOrPhone { get; set; } = string.Empty;
    }
}
