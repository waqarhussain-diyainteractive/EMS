using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class FacultyRepository : GenericRepository<Faculty>, IFacultyRepository
    {
        public FacultyRepository(ApplicationDbContext context) : base(context) { }

        public async Task<List<Faculty>> GetAllFacultyWithUserAsync()
        {
            return await _context.Faculties.Include(f => f.User).ThenInclude(u => u.Role).ToListAsync();
        }

        public async Task<Faculty?> GetFacultyByIdWithUserAsync(int id)
        {
            return await _context.Faculties.Include(f => f.User).ThenInclude(u => u.Role).FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<bool> IsEmployeeIdUniqueAsync(string employeeId)
        {
            return !await _context.Faculties.IgnoreQueryFilters().AnyAsync(f => f.EmployeeId == employeeId);
        }

        public async Task<bool> IsCNICUniqueAsync(string cnic)
        {
            return !await _context.Faculties.IgnoreQueryFilters().AnyAsync(f => f.CNIC == cnic);
        }

        public async Task<PaginatedResult<Faculty>> GetPaginatedFacultyAsync(PaginationFilter filter)
        {
            // Full pagination, searching, and sorting can be implemented here, similar to the UserRepository
            var query = _context.Faculties.Include(f => f.User).ThenInclude(u => u.Role);
            var totalRecords = await query.CountAsync();
            var pagedData = await query.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize).ToListAsync();
            return new PaginatedResult<Faculty> { Data = pagedData, TotalRecords = totalRecords };
        }
    }
}
