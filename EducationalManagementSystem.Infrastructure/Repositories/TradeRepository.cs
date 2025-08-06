using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class TradeRepository : GenericRepository<Trade>, ITradeRepository
    {
        public TradeRepository(ApplicationDbContext context) : base(context) { }

        public async Task<bool> IsNameUniqueAsync(string name, int? currentId = null)
        {
            var query = _context.Trades.IgnoreQueryFilters().Where(t => t.Name == name);
            if (currentId.HasValue)
            {
                query = query.Where(t => t.Id != currentId.Value);
            }
            return !await query.AnyAsync();
        }

        public async Task<PaginatedResult<Trade>> GetPaginatedTradesAsync(PaginationFilter filter)
        {
            IQueryable<Trade> query = _context.Trades;

            // If IncludeDeleted is true, disable the global soft-delete filter for this query.
            if (filter.IncludeDeleted)
            {
                query = query.IgnoreQueryFilters();
            }

            // Filter by IsActive status if a value is provided.
            if (filter.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == filter.IsActive.Value);
            }

            // Case-insensitive search term filter.
            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                query = query.Where(t =>
                    t.Name.ToLower().Contains(searchTerm) ||
                    (t.Description != null && t.Description.ToLower().Contains(searchTerm))
                );
            }

            // Dynamic sorting logic.
            if (string.IsNullOrWhiteSpace(filter.SortBy))
            {
                // Default sort order is by the Trade's primary key, descending.
                query = query.OrderByDescending(t => t.Id);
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

            return new PaginatedResult<Trade> { Data = pagedData, TotalRecords = totalRecords };
        }
    }
}
