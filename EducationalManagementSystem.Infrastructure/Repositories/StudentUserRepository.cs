using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class StudentUserRepository : GenericRepository<StudentUser>, IStudentUserRepository
    {
        public StudentUserRepository(ApplicationDbContext context) : base(context) { }

        public async Task<StudentUser?> GetUserByEmailAsync(string email)
        {
            return await _context.StudentUsers.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<StudentUser?> GetUserByPhoneAsync(string phone)
        {
            return await _context.StudentUsers.FirstOrDefaultAsync(u => u.PhoneNumber == phone);
        }

        public async Task<bool> IsEmailUniqueAsync(string email)
        {
            return !await _context.StudentUsers.IgnoreQueryFilters().AnyAsync(u => u.Email == email);
        }

        public async Task<bool> IsPhoneNumberUniqueAsync(string phone)
        {
            return !await _context.StudentUsers.IgnoreQueryFilters().AnyAsync(u => u.PhoneNumber == phone);
        }

        public async Task<StudentUser?> GetUserByEmailEvenIfDeletedAsync(string email)
        {
            return await _context.StudentUsers.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<StudentUser?> GetUserByPhoneEvenIfDeletedAsync(string phone)
        {
            return await _context.StudentUsers.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.PhoneNumber == phone);
        }
    }
}
