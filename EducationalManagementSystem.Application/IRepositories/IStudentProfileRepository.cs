using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface IStudentProfileRepository : IGenericRepository<StudentProfile>
    {
        Task<StudentProfile?> GetStudentByIdWithUserAsync(int id);
        Task<List<StudentProfile>> GetAllStudentsWithUserAsync();
        Task<bool> IsCNICUniqueAsync(string? cnic);
    }
}
