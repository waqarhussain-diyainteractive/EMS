using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface IAttendanceRecordRepository : IGenericRepository<AttendanceRecord>
    {
        Task<List<AttendanceRecord>> GetAttendanceForBatchOnDateAsync(int tradeBatchId, DateOnly date);
        Task<PaginatedResult<AttendanceRecord>> GetPaginatedAdminReportAsync(AttendanceReportFilter filter);
    }
}
