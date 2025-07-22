using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Faculty
{
    public class MyFacultyProfileUpdateDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Qualification { get; set; }
        public string? Experience { get; set; }
        public string? Specialization { get; set; }
    }
}
