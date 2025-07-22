using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Auth
{
    public class RefreshTokenRequestDto
    {
        [Required]
        public string AccessToken { get; set; } = string.Empty;

        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
