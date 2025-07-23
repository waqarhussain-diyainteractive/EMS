using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.ExaminationBoard
{
    public class CreateBoardDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        [EmailAddress]
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string? Address { get; set; }
    }
}
