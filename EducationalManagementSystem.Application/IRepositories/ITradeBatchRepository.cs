using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface ITradeBatchRepository : IGenericRepository<TradeBatch>
    {
        Task<PaginatedResult<TradeBatch>> GetAllBatchesWithDetailsAsync(PaginationFilter filter);
        Task<TradeBatch?> GetBatchByIdWithDetailsAsync(int id);
        Task<bool> IsBatchNumberUniqueAsync(string batchNumber, int? currentId = null);
    }
}
