namespace EducationalManagementSystem.Shared.DTOs.Faculty
{
    public class FacultyBatchDto
    {
        public int Id { get; set; }
        public string? BatchNumber { get; set; }
        public string? TradeName { get; set; }
        public int StudentsCount { get; set; }
    }
}
