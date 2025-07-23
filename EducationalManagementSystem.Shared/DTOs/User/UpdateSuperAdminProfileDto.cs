using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.User
{
    public class UpdateSuperAdminProfileDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        // Optional: Only provide a value if you want to change the password
        [MinLength(6)]
        public string? Password { get; set; }
        
    }
}
