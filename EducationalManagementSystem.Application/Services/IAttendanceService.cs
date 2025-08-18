using EducationalManagementSystem.Shared.DTOs.Attendance;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.Services
{
    public interface IAttendanceService
    {
        Task<ApiResponse<List<AttendanceSheetStudentDto>>> GetAttendanceSheetAsync(int tradeBatchId, DateOnly date);
        Task<ApiResponse> MarkAttendanceAsync(MarkAttendanceDto request);
        Task<ApiResponse<PaginatedResult<AdminAttendanceRecordDto>>> GetAdminAttendanceReportAsync(AttendanceReportFilter filter);
    }
}
