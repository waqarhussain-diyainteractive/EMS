using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class FeeTransactionRepository : GenericRepository<FeeTransaction>, IFeeTransactionRepository
    {
        public FeeTransactionRepository(ApplicationDbContext context) : base(context) { }

        public async Task<PaginatedResult<FeeTransaction>> GetPaginatedTransactionsAsync(FeeTransactionFilter filter)
        {
            IQueryable<FeeTransaction> query = _context.FeeTransactions
                .Include(t => t.StudentProfile)
                .ThenInclude(p => p.StudentTrades)
                .ThenInclude(st => st.TradeBatch);

            // Search Term
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.ToLower();
                int searchId = 0;
                bool isNumeric = int.TryParse(filter.SearchTerm, out searchId);

                query = query.Where(t =>
                    t.StudentProfile.Name.ToLower().Contains(term) ||
                    (t.StudentProfile.GRNumber != null && t.StudentProfile.GRNumber.ToLower().Contains(term)) ||
                    (t.TransactionReference != null && t.TransactionReference.ToLower().Contains(term)) ||
                    (isNumeric && t.StudentProfile.Id == searchId)
                );
            }

            // Trade Filter
            if (filter.TradeId.HasValue)
            {
                query = query.Where(t => t.StudentProfile.StudentTrades.Any(st => st.TradeBatch.ExaminationBoardTrade.TradeId == filter.TradeId.Value));
            }

            // Batch Filter
            if (filter.BatchId.HasValue)
            {
                query = query.Where(t => t.StudentProfile.StudentTrades.Any(st => st.TradeBatchId == filter.BatchId.Value));
            }

            // Student Status Filter
            if (!string.IsNullOrWhiteSpace(filter.StudentStatus))
            {
                if (Enum.TryParse<StudentStatus>(filter.StudentStatus, true, out var statusEnum))
                {
                    query = query.Where(t => t.StudentProfile.Status == statusEnum);
                }
            }

            // Payment Status Filter (if you add this to the UI)
            if (filter.Status.HasValue)
            {
                query = query.Where(t => t.Status == filter.Status.Value);
            }

            if (string.IsNullOrWhiteSpace(filter.SortBy))
            {
                query = query.OrderByDescending(ft => ft.PaymentDate);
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

            return new PaginatedResult<FeeTransaction> { Data = pagedData, TotalRecords = totalRecords };
        }
    }
}
