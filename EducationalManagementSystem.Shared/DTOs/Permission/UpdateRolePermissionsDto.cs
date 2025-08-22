using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Permission
{
    public class UpdateRolePermissionsDto
    {
        [Required]
        public List<int> PermissionIds { get; set; } = new List<int>();
    }
}
