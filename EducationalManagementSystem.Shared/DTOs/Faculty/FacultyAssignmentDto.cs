namespace EducationalManagementSystem.Shared.DTOs.Faculty
{
    public class FacultyAssignmentDto
    {
        public int AssignmentId { get; set; }
        public string? AssignmentType { get; set; } // "General" or "Specific"
        public string? TradeName { get; set; }
        public string? BatchNumber { get; set; } // Null for General assignments
        public bool IsActive { get; set; }
    }
}
