using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface IStudentTradeRepository : IGenericRepository<StudentTrade>
    {
        Task<StudentTrade?> GetEnrollmentByIdWithDetailsAsync(int id);
    }
}
