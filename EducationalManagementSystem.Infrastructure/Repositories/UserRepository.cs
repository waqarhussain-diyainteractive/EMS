using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context) { }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email && u.IsActive == true);
        }

        public async Task<User?> GetUserByPhoneAsync(string phone)
        {
            return await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.PhoneNumber == phone && u.IsActive == true);
        }

        public async Task<User?> GetUserByIdWithRoleAsync(int id)
        {
            return await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> IsEmailUniqueAsync(string email)
        {
            return !await _context.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == email);
        }

        public async Task<bool> IsPhoneNumberUniqueAsync(string phone)
        {
            return !await _context.Users.IgnoreQueryFilters().AnyAsync(u => u.PhoneNumber == phone);
        }

        public async Task<PaginatedResult<User>> GetPaginatedUsersAsync(PaginationFilter filter)
        {
            IQueryable<User> query = _context.Users;

            if (filter.IncludeDeleted)
                query = query.IgnoreQueryFilters();

            query = query.Include(u => u.Role);

            if (filter.IsActive.HasValue)
                query = query.Where(u => u.IsActive == filter.IsActive.Value);

            // Existing search term filter
            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                query = query.Where(u =>
                    u.Name!.ToLower().Contains(searchTerm) ||
                    u.Email!.ToLower().Contains(searchTerm) ||
                    u.PhoneNumber!.Contains(searchTerm)
                );
            }

            // Existing dynamic sorting logic
            if (string.IsNullOrWhiteSpace(filter.SortBy))
            {
                query = query.OrderByDescending(u => u.Id);
            }
            else
            {
                // This logic correctly handles sorting by nested properties like "Role.Name"
                var sortOrder = filter.SortDescending ? "descending" : "ascending";
                query = query.OrderBy($"{filter.SortBy} {sortOrder}");
            }

            var totalRecords = await query.CountAsync();
            var pagedData = await query.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize).ToListAsync();

            return new PaginatedResult<User> { Data = pagedData, TotalRecords = totalRecords };
        }

        public async Task<User?> GetUserByEmailEvenIfDeletedAsync(string email)
        {
            return await _context.Users.IgnoreQueryFilters().Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserByPhoneEvenIfDeletedAsync(string phone)
        {
            return await _context.Users.IgnoreQueryFilters().Include(u => u.Role).FirstOrDefaultAsync(u => u.PhoneNumber == phone);
        }
    }
}