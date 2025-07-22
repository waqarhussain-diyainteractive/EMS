using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByPhoneAsync(string phone);
        Task<User?> GetUserByIdWithRoleAsync(int id);
        Task<PaginatedResult<User>> GetPaginatedUsersAsync(PaginationFilter filter);
        Task<bool> IsEmailUniqueAsync(string email);
        Task<bool> IsPhoneNumberUniqueAsync(string phone);
        Task<User?> GetUserByEmailEvenIfDeletedAsync(string email);
        Task<User?> GetUserByPhoneEvenIfDeletedAsync(string phone);
    }
}
