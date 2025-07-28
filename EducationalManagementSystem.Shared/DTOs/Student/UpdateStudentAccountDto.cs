using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Student
{
    public class UpdateStudentAccountDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public bool IsActive { get; set; }
    }
}
