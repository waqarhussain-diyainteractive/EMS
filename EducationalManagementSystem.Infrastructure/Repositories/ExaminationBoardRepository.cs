using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class ExaminationBoardRepository : GenericRepository<ExaminationBoard>, IExaminationBoardRepository
    {
        public ExaminationBoardRepository(ApplicationDbContext context) : base(context) { }

        public async Task<bool> IsNameUniqueAsync(string name, int? currentId = null)
        {
            var query = _context.ExaminationBoards.IgnoreQueryFilters().Where(b => b.Name == name);
            if (currentId.HasValue)
            {
                query = query.Where(b => b.Id != currentId.Value);
            }
            return !await query.AnyAsync();
        }

        // --- NEW ENHANCED METHOD ---
        public async Task<PaginatedResult<ExaminationBoard>> GetPaginatedBoardsAsync(PaginationFilter filter)
        {
            IQueryable<ExaminationBoard> query = _context.ExaminationBoards;

            // Searching
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                query = query.Where(b => b.Name.Contains(filter.SearchTerm) ||
                                         (b.Description != null && b.Description.Contains(filter.SearchTerm)));
            }

            if (filter.IncludeDeleted)
                query = query.IgnoreQueryFilters();

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                if (filter.Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(b => b.IsActive == true);
                }
                else if (filter.Status.Equals("Inactive", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(b => b.IsActive == false);
                }
            }

            // Sorting
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var sortOrder = filter.SortDescending ? "descending" : "ascending";
                query = query.OrderBy($"{filter.SortBy} {sortOrder}");
            }
            else
            {
                query = query.OrderBy(b => b.CreatedAt);
            }

            // Get total count before pagination
            var totalRecords = await query.CountAsync();

            // Pagination
            var pagedData = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new PaginatedResult<ExaminationBoard> { Data = pagedData, TotalRecords = totalRecords };
        }
    }
}
