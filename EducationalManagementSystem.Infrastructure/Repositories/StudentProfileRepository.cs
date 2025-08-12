using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class StudentProfileRepository : GenericRepository<StudentProfile>, IStudentProfileRepository
    {
        public StudentProfileRepository(ApplicationDbContext context) : base(context) { }

        public async Task<PaginatedResult<StudentProfile>> GetAllStudentsWithUserAsync(StudentPaginationFilter filter)
        {
            IQueryable<StudentProfile> query = _context.StudentProfiles
                .Include(p => p.StudentUser)
                .Include(p => p.Documents)
                .Include(p => p.StudentTrades)
                    .ThenInclude(st => st.TradeBatch)
                        .ThenInclude(tb => tb.ExaminationBoardTrade)
                            .ThenInclude(ebt => ebt.Trade)
                .Include(p => p.StudentTrades)
                     .ThenInclude(st => st.TradeBatch)
                        .ThenInclude(tb => tb.ExaminationBoardTrade)
                            .ThenInclude(ebt => ebt.ExaminationBoard);

            if (filter.IncludeDeleted)
                query = query.IgnoreQueryFilters();

            // --- NEW: Advanced Filtering Logic ---
            if (filter.Status.HasValue)
                query = query.Where(p => p.Status == filter.Status.Value);

            if (filter.TradeId.HasValue)
                query = query.Where(p => p.StudentTrades.Any(st => st.TradeBatch.ExaminationBoardTrade.TradeId == filter.TradeId.Value));

            if (filter.BatchId.HasValue)
                query = query.Where(p => p.StudentTrades.Any(st => st.TradeBatchId == filter.BatchId.Value));

            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(searchTerm) ||
                    (p.GRNumber != null && p.GRNumber.ToLower().Contains(searchTerm)) ||
                    (p.CNIC != null && p.CNIC.Contains(searchTerm)) ||
                    p.StudentUser.Email.ToLower().Contains(searchTerm) ||
                    p.StudentUser.PhoneNumber.Contains(searchTerm)
                );
            }

            if (string.IsNullOrWhiteSpace(filter.SortBy))
            {
                query = query.OrderByDescending(p => p.Id);
            }
            else
            {
                var sortOrder = filter.SortDescending ? "descending" : "ascending";
                query = query.OrderBy($"{filter.SortBy} {sortOrder}");
            }

            var totalRecords = await query.CountAsync();
            var pagedData = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new PaginatedResult<StudentProfile> { Data = pagedData, TotalRecords = totalRecords };
        }

        public async Task<StudentProfile?> GetStudentByIdWithUserAsync(int id)
        {
            return await _context.StudentProfiles
                .Include(p => p.StudentUser)
                .Include(p => p.Documents)
                .Include(p => p.StudentTrades)
                    .ThenInclude(st => st.TradeBatch)
                        .ThenInclude(tb => tb.ExaminationBoardTrade)
                            .ThenInclude(ebt => ebt.Trade)
                .Include(p => p.StudentTrades)
                    .ThenInclude(st => st.TradeBatch)
                        .ThenInclude(tb => tb.ExaminationBoardTrade)
                            .ThenInclude(ebt => ebt.ExaminationBoard)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> IsCNICUniqueAsync(string? cnic)
        {
            if (string.IsNullOrWhiteSpace(cnic))
            {
                return true;
            }
            return !await _context.StudentProfiles.IgnoreQueryFilters().AnyAsync(s => s.CNIC == cnic);
        }
    }
}
