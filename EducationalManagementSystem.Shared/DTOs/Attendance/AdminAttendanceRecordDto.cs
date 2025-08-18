namespace EducationalManagementSystem.Shared.DTOs.Attendance
{
    public class AdminAttendanceRecordDto
    {
        public int Id { get; set; }
        public string? StudentName { get; set; }
        public string? GRNumber { get; set; }
        public DateTime Date { get; set; }
        public string? TradeName { get; set; }
        public string? BatchNumber { get; set; }
        public string? Status { get; set; }
        public string? MarkedByFaculty { get; set; }
    }
}
