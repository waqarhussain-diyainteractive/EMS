using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface IFeeTransactionRepository : IGenericRepository<FeeTransaction>
    {
        Task<PaginatedResult<FeeTransaction>> GetPaginatedTransactionsAsync(FeeTransactionFilter filter);
    }
}
