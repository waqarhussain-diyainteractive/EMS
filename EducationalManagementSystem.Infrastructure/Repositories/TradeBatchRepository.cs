using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class TradeBatchRepository : GenericRepository<TradeBatch>, ITradeBatchRepository
    {
        public TradeBatchRepository(ApplicationDbContext context) : base(context) { }

        public async Task<PaginatedResult<TradeBatch>> GetAllBatchesWithDetailsAsync(PaginationFilter filter)
        {
            IQueryable<TradeBatch> query = _context.TradeBatches
                .Include(b => b.ExaminationBoardTrade)
                    .ThenInclude(ebt => ebt.Trade)
                .Include(b => b.ExaminationBoardTrade)
                    .ThenInclude(ebt => ebt.ExaminationBoard);

            if (filter.IncludeDeleted)
                query = query.IgnoreQueryFilters();

            if (!string.IsNullOrEmpty(filter.Status))
            {
                // Use Enum.TryParse for safe conversion. This is case-insensitive by default.
                if (Enum.TryParse<BatchStatus>(filter.Status, true, out var statusEnum))
                {
                    query = query.Where(f => f.Status == statusEnum);
                }
            }

            // Search term filter for batch, trade, and board properties.
            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                query = query.Where(b =>
                    b.BatchNumber.ToLower().Contains(searchTerm) ||
                    b.Session.ToString().ToLower().Contains(searchTerm) ||
                    b.ExaminationBoardTrade.Trade.Name.ToLower().Contains(searchTerm) ||
                    b.ExaminationBoardTrade.ExaminationBoard.Name.ToLower().Contains(searchTerm)
                );
            }

            // Dynamic sorting logic.
            if (string.IsNullOrWhiteSpace(filter.SortBy))
            {
                query = query.OrderByDescending(b => b.Id);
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

            return new PaginatedResult<TradeBatch> { Data = pagedData, TotalRecords = totalRecords };

        }

        public async Task<TradeBatch?> GetBatchByIdWithDetailsAsync(int id)
        {
            return await _context.TradeBatches
                .Include(b => b.ExaminationBoardTrade)
                    .ThenInclude(ebt => ebt.Trade)
                .Include(b => b.ExaminationBoardTrade)
                    .ThenInclude(ebt => ebt.ExaminationBoard)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<bool> IsBatchNumberUniqueAsync(string batchNumber, int? currentId = null)
        {
            var query = _context.TradeBatches.IgnoreQueryFilters()
                .Where(b => b.BatchNumber.ToLower() == batchNumber.ToLower());
            if (currentId.HasValue)
            {
                query = query.Where(b => b.Id != currentId.Value);
            }
            return !await query.AnyAsync();
        }
    }
}
