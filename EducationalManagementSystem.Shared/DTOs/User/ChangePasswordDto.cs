using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.User
{
    public class ChangePasswordDto
    {
        [Required]
        public string OldPassword { get; set; } = string.Empty;

        [Required]
        [MinLength(3)]
        public string NewPassword { get; set; } = string.Empty;
    }
}
