using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface IFacultyRepository : IGenericRepository<Faculty>
    {
        Task<Faculty?> GetFacultyByIdWithUserAsync(int id);
        Task<List<Faculty>> GetAllFacultyWithUserAsync();
        Task<bool> IsEmployeeIdUniqueAsync(string employeeId);
        Task<bool> IsCNICUniqueAsync(string cnic);
        Task<PaginatedResult<Faculty>> GetPaginatedFacultyAsync(PaginationFilter filter);
    }
}
