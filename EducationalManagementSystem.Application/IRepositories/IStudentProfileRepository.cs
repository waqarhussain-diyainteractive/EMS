using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface IStudentProfileRepository : IGenericRepository<StudentProfile>
    {
        Task<PaginatedResult<StudentProfile>> GetAllStudentsWithUserAsync(StudentPaginationFilter filter);
        Task<StudentProfile?> GetStudentByIdWithUserAsync(int id);
        Task<bool> IsCNICUniqueAsync(string? cnic);
    }
}
