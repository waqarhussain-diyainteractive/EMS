using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class FeeTransactionRepository : GenericRepository<FeeTransaction>, IFeeTransactionRepository
    {
        public FeeTransactionRepository(ApplicationDbContext context) : base(context) { }

        public async Task<PaginatedResult<FeeTransaction>> GetPaginatedTransactionsAsync(PaginationFilter filter)
        {
            IQueryable<FeeTransaction> query = _context.FeeTransactions
                .Include(ft => ft.StudentProfile)
                .ThenInclude(sp => sp.StudentUser);

            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                query = query.Where(ft =>
                    (ft.StudentProfile.Name.ToLower().Contains(searchTerm)) ||
                    (ft.StudentProfile.GRNumber != null && ft.StudentProfile.GRNumber.ToLower().Contains(searchTerm)) ||
                    (ft.TransactionReference != null && ft.TransactionReference.ToLower().Contains(searchTerm))
                );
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
