using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class FacultyRepository : GenericRepository<Faculty>, IFacultyRepository
    {
        public FacultyRepository(ApplicationDbContext context) : base(context) { }

        public async Task<List<Faculty>> GetAllFacultyWithUserAsync()
        {
            return await _context.Faculties.Include(f => f.User).ThenInclude(u => u.Role).ToListAsync();
        }

        public async Task<Faculty?> GetFacultyByIdWithUserAsync(int id)
        {
            return await _context.Faculties.Include(f => f.User).ThenInclude(u => u.Role).FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<bool> IsEmployeeIdUniqueAsync(string employeeId)
        {
            return !await _context.Faculties.IgnoreQueryFilters().AnyAsync(f => f.EmployeeId == employeeId);
        }

        public async Task<bool> IsCNICUniqueAsync(string cnic)
        {
            return !await _context.Faculties.IgnoreQueryFilters().AnyAsync(f => f.CNIC == cnic);
        }

        public async Task<PaginatedResult<Faculty>> GetPaginatedFacultyAsync(PaginationFilter filter)
        {
            IQueryable<Faculty> query = _context.Faculties
                 .Include(f => f.User)
                    .ThenInclude(u => u.Role)
                 .Include(f => f.FacultyTrades)
                    .ThenInclude(ft => ft.Trade)
                 .Include(f => f.FacultyAssignments)
                    .ThenInclude(fa => fa.TradeBatch)
                        .ThenInclude(tb => tb.ExaminationBoardTrade)
                            .ThenInclude(ebt => ebt.Trade);

            if (filter.IncludeDeleted)
                query = query.IgnoreQueryFilters();

            if (!string.IsNullOrEmpty(filter.Status))
            {
                // Use Enum.TryParse for safe conversion. This is case-insensitive by default.
                if (Enum.TryParse<FacultyStatus>(filter.Status, true, out var statusEnum))
                {
                    query = query.Where(f => f.Status == statusEnum);
                }
            }

            // Search term filter for both faculty and user properties.
            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                query = query.Where(f =>
                    // Search in User properties
                    (f.User.Name != null && f.User.Name.ToLower().Contains(searchTerm)) ||
                    (f.User.Email != null && f.User.Email.ToLower().Contains(searchTerm)) ||
                    // Search in Faculty properties
                    f.EmployeeId.ToLower().Contains(searchTerm) ||
                    f.CNIC.Contains(searchTerm)
                );
            }

            // Dynamic sorting logic.
            if (string.IsNullOrWhiteSpace(filter.SortBy))
            {
                // Default sort order is by the Faculty's primary key, descending.
                query = query.OrderByDescending(f => f.Id);
            }
            else
            {
                // This handles sorting by both direct properties (e.g., "EmployeeId")
                // and nested properties (e.g., "User.Name").
                var sortOrder = filter.SortDescending ? "descending" : "ascending";
                query = query.OrderBy($"{filter.SortBy} {sortOrder}");
            }

            var totalRecords = await query.CountAsync();
            var pagedData = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new PaginatedResult<Faculty> { Data = pagedData, TotalRecords = totalRecords };

        }
    }
}
