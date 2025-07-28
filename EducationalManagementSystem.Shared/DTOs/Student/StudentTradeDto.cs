using EducationalManagementSystem.Domain.Enums;

namespace EducationalManagementSystem.Shared.DTOs.Student
{
    public class StudentTradeDto
    {
        public int EnrollmentId { get; set; }
        public string TradeName { get; set; } = string.Empty;
        public string BoardName { get; set; } = string.Empty;
        public string BatchNumber { get; set; } = string.Empty;
        public Session Session { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public bool IsActive { get; set; }
    }
}
