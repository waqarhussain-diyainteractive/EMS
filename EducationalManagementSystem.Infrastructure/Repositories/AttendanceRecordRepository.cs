using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class AttendanceRecordRepository : GenericRepository<AttendanceRecord>, IAttendanceRecordRepository
    {
        public AttendanceRecordRepository(ApplicationDbContext context) : base(context) { }

        public async Task<List<AttendanceRecord>> GetAttendanceForBatchOnDateAsync(int tradeBatchId, DateOnly date)
        {
            return await _context.AttendanceRecords
                .Where(ar => ar.TradeBatchId == tradeBatchId && ar.Date == date)
                .ToListAsync();
        }

        public async Task<PaginatedResult<AttendanceRecord>> GetPaginatedAdminReportAsync(AttendanceReportFilter filter)
        {
            IQueryable<AttendanceRecord> query = _context.AttendanceRecords
                .Include(ar => ar.StudentProfile)
                .Include(ar => ar.TradeBatch)
                    .ThenInclude(tb => tb.ExaminationBoardTrade)
                        .ThenInclude(ebt => ebt.Trade)
                .Include(ar => ar.MarkedByFaculty)
                    .ThenInclude(f => f.User);

            // --- THIS IS THE FIX ---
            // 1. Pre-convert the filter's DateTime? to DateOnly? outside the query.
            DateOnly? startDateOnly = filter.StartDate.HasValue ? DateOnly.FromDateTime(filter.StartDate.Value) : null;
            DateOnly? endDateOnly = filter.EndDate.HasValue ? DateOnly.FromDateTime(filter.EndDate.Value) : null;

            // 2. Apply filters using the clean, pre-converted DateOnly variables.
            if (startDateOnly.HasValue)
            {
                query = query.Where(ar => ar.Date >= startDateOnly.Value);
            }
            if (endDateOnly.HasValue)
            {
                query = query.Where(ar => ar.Date <= endDateOnly.Value);
            }
            // --- END OF FIX ---

            if (filter.TradeId.HasValue)
            {
                query = query.Where(ar => ar.TradeBatch.ExaminationBoardTrade.TradeId == filter.TradeId.Value);
            }

            if (filter.BatchId.HasValue)
            {
                query = query.Where(ar => ar.TradeBatchId == filter.BatchId.Value);
            }

            // Get total count before pagination
            var totalRecords = await query.CountAsync();

            var pagedData = await query
                .OrderByDescending(ar => ar.Date)
                .ThenBy(ar => ar.StudentProfile.Name)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new PaginatedResult<AttendanceRecord> { Data = pagedData, TotalRecords = totalRecords };
        }
    }
}
