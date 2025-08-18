using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class ConsumableUsageRepository : GenericRepository<ConsumableUsage>, IConsumableUsageRepository
    {
        public ConsumableUsageRepository(ApplicationDbContext context) : base(context) { }

        public async Task<ConsumableUsage?> GetByIdWithDetailsAsync(int id)
        {
            return await GetQueryWithDetails().FirstOrDefaultAsync(cu => cu.Id == id);
        }

        public async Task<PaginatedResult<ConsumableUsage>> GetPaginatedUsageReportAsync(ConsumableUsageFilter filter)
        {
            IQueryable<ConsumableUsage> query = GetQueryWithDetails();

            // Apply Date Range Filter
            if (filter.StartDate.HasValue)
            {
                query = query.Where(u => u.UsageDate.Date >= filter.StartDate.Value.Date);
            }
            if (filter.EndDate.HasValue)
            {
                query = query.Where(u => u.UsageDate.Date <= filter.EndDate.Value.Date);
            }

            // Apply Trade Filter
            if (filter.TradeId.HasValue)
            {
                query = query.Where(u => u.TradeId == filter.TradeId.Value);
            }

            // Apply Batch Filter
            if (filter.BatchId.HasValue)
            {
                query = query.Where(u => u.TradeBatchId == filter.BatchId.Value);
            }

            // Get total count for pagination before skipping/taking
            var totalRecords = await query.CountAsync();

            var pagedData = await query
                .OrderByDescending(u => u.UsageDate) // Default sort order
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new PaginatedResult<ConsumableUsage> { Data = pagedData, TotalRecords = totalRecords };
        }

        #region Helper Method
        private IQueryable<ConsumableUsage> GetQueryWithDetails()
        {
            return _context.ConsumableUsages
                .Include(cu => cu.Consumable)
                .Include(cu => cu.Faculty)
                    .ThenInclude(f => f.User)
                        .ThenInclude(u => u.Role) // Ensure Role is loaded for the name
                .Include(cu => cu.TradeBatch)
                    .ThenInclude(tb => tb.ExaminationBoardTrade)
                        .ThenInclude(ebt => ebt.Trade)
                .Include(cu => cu.TradeBatch)
                    .ThenInclude(tb => tb.ExaminationBoardTrade)
                        .ThenInclude(ebt => ebt.ExaminationBoard)
                .AsSplitQuery(); // This is the key to solving the data duplication issue
        }
        #endregion
    }
}
