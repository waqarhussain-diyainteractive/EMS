using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.User
{
    public class AdminUpdateUserDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public bool IsActive { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Invalid Role ID.")]
        public int RoleId { get; set; }
    }
}
