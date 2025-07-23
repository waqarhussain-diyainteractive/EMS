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

            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                query = query.Where(t => t.Name.Contains(filter.SearchTerm) || (t.Description != null && t.Description.Contains(filter.SearchTerm)));
            }

            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var sortOrder = filter.SortDescending ? "descending" : "ascending";
                query = query.OrderBy($"{filter.SortBy} {sortOrder}");
            }
            else
            {
                query = query.OrderBy(t => t.Name);
            }

            var totalRecords = await query.CountAsync();
            var pagedData = await query.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize).ToListAsync();
            return new PaginatedResult<Trade> { Data = pagedData, TotalRecords = totalRecords };
        }
    }
}
