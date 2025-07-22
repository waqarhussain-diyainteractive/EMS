using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface IStudentUserRepository : IGenericRepository<StudentUser>
    {
        Task<StudentUser?> GetUserByEmailAsync(string email);
        Task<StudentUser?> GetUserByPhoneAsync(string phone);
        Task<bool> IsEmailUniqueAsync(string email);
        Task<bool> IsPhoneNumberUniqueAsync(string phone);
        Task<StudentUser?> GetUserByEmailEvenIfDeletedAsync(string email);
        Task<StudentUser?> GetUserByPhoneEvenIfDeletedAsync(string phone);
    }
}
