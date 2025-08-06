using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Role
{
    public class CreateUpdateRoleDto
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;
    }
}
