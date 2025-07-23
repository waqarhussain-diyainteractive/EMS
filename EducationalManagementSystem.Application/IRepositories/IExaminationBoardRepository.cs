using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface IExaminationBoardRepository : IGenericRepository<ExaminationBoard>
    {
        Task<bool> IsNameUniqueAsync(string name, int? currentId = null);
        Task<PaginatedResult<ExaminationBoard>> GetPaginatedBoardsAsync(PaginationFilter filter);
    }
}
