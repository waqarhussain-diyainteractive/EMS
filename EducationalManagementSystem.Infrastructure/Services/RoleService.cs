using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.DTOs.Role;
using EducationalManagementSystem.Shared.Models;
using System.Net;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class RoleService : IRoleService
    {
        private readonly IGenericRepository<Domain.Entities.Role> _roleRepository;

        public RoleService(IGenericRepository<Domain.Entities.Role> roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<ApiResponse<List<RoleDto>>> GetAllRolesAsync()
        {
            var roles = await _roleRepository.GetAllAsync();

            // Filter out the SuperAdmin role and map to DTO
            var filteredRoles = roles
                .Where(r => r.Name != nameof(UserRole.SuperAdmin))
                .Select(r => new RoleDto { Id = r.Id, Name = r.Name })
                .ToList();

            return new ApiResponse<List<RoleDto>>
            {
                Success = true,
                Data = filteredRoles,
                StatusCode = (int)HttpStatusCode.OK
            };
        }
    }
}
