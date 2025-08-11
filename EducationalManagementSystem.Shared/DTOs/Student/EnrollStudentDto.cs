using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Student
{
    public class EnrollStudentDto
    {
        [Required]
        public int TradeBatchId { get; set; }
    }
}
