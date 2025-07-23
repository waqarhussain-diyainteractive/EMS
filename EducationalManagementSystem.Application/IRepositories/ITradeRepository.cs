using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface ITradeRepository : IGenericRepository<Trade>
    {
        Task<bool> IsNameUniqueAsync(string name, int? currentId = null);
        Task<PaginatedResult<Trade>> GetPaginatedTradesAsync(PaginationFilter filter);
    }
}
