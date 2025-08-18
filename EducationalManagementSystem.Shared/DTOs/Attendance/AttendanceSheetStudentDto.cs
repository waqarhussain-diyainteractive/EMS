using EducationalManagementSystem.Domain.Enums;

namespace EducationalManagementSystem.Shared.DTOs.Attendance
{
    public class AttendanceSheetStudentDto
    {
        public int StudentProfileId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string? GRNumber { get; set; }
        public AttendanceStatus? Status { get; set; } // Null if not yet marked
    }

    // MarkAttendanceDto.cs - The request body for marking attendance
    public class MarkAttendanceDto
    {
        public int StudentProfileId { get; set; }
        public int TradeBatchId { get; set; }
        public DateOnly Date { get; set; }
        public AttendanceStatus Status { get; set; }
        public string? Remarks { get; set; }
    }
}
