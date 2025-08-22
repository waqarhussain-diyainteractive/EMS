using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.Role;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Security.Claims;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class RoleService : IRoleService
    {
        private readonly IGenericRepository<Role> _roleRepository;
        private readonly IUserRepository _userRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        // A list of protected roles that cannot be edited or deleted.
        private readonly List<string> _protectedRoles = new List<string>
        {
            nameof(Domain.Enums.UserRole.SuperAdmin),
            nameof(Domain.Enums.UserRole.Admin)
        };

        public RoleService(IGenericRepository<Role> roleRepository, IUserRepository userRepository, IHttpContextAccessor httpContextAccessor)
        {
            _roleRepository = roleRepository;
            _userRepository = userRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ApiResponse<List<RoleDto>>> GetAllRolesAsync()
        {
            // Get the role of the currently logged-in user from their token.
            var currentUserRole = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Role)?.Value;

            var roles = await _roleRepository.GetAllAsync();
            var rolesQuery = roles.AsQueryable();

            if (currentUserRole != nameof(Domain.Enums.UserRole.SuperAdmin))
            {
                rolesQuery = rolesQuery.Where(r => r.Name != nameof(Domain.Enums.UserRole.SuperAdmin));
            }

            var finalRoles = rolesQuery
                .Select(r => new RoleDto { Id = r.Id, Name = r.Name })
                .OrderBy(r => r.Id)
                .ToList();

            return new ApiResponse<List<RoleDto>> { Success = true, Data = finalRoles, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<RoleDto>> GetRoleByIdAsync(int id)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null)
                return new ApiResponse<RoleDto> { Success = false, Message = "Role not found.", StatusCode = (int)HttpStatusCode.NotFound };
            return new ApiResponse<RoleDto> { Success = true, Data = new RoleDto { Id = role.Id, Name = role.Name }, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<RoleDto>> CreateRoleAsync(CreateUpdateRoleDto request)
        {
            var existingRole = (await _roleRepository.FindAsync(r => r.Name.ToLower() == request.Name.ToLower())).FirstOrDefault();
            if (existingRole != null)
                return new ApiResponse<RoleDto> { Success = false, Message = "A role with this name already exists.", StatusCode = (int)HttpStatusCode.BadRequest };

            var newRole = new Role { Name = request.Name };
            var createdRole = await _roleRepository.AddAsync(newRole);

            return new ApiResponse<RoleDto> { Success = true, Data = new RoleDto { Id = createdRole.Id, Name = createdRole.Name }, Message = SuccessMessages.CREATED_SUCCESS, StatusCode = (int)HttpStatusCode.Created };
        }

        public async Task<ApiResponse<RoleDto>> UpdateRoleAsync(int id, CreateUpdateRoleDto request)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null)
                return new ApiResponse<RoleDto> { Success = false, Message = "Role not found.", StatusCode = (int)HttpStatusCode.NotFound };

            if (_protectedRoles.Contains(role.Name))
                return new ApiResponse<RoleDto> { Success = false, Message = $"The '{role.Name}' role is protected and cannot be modified.", StatusCode = (int)HttpStatusCode.Forbidden };

            var existingRole = (await _roleRepository.FindAsync(r => r.Name.ToLower() == request.Name.ToLower() && r.Id != id)).FirstOrDefault();
            if (existingRole != null)
                return new ApiResponse<RoleDto> { Success = false, Message = "A role with this name already exists.", StatusCode = (int)HttpStatusCode.BadRequest };

            role.Name = request.Name;
            await _roleRepository.UpdateAsync(role);

            return new ApiResponse<RoleDto> { Success = true, Data = new RoleDto { Id = role.Id, Name = role.Name }, Message = SuccessMessages.UPDATED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse> DeleteRoleAsync(int id)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null)
                return new ApiResponse { Success = false, Message = "Role not found.", StatusCode = (int)HttpStatusCode.NotFound };

            if (_protectedRoles.Contains(role.Name))
                return new ApiResponse { Success = false, Message = $"The '{role.Name}' role is protected and cannot be deleted.", StatusCode = (int)HttpStatusCode.Forbidden };

            var isRoleInUse = await _userRepository.ExistsAsync(u => u.RoleId == id);
            if (isRoleInUse)
                return new ApiResponse { Success = false, Message = "This role cannot be deleted because it is currently assigned to one or more users.", StatusCode = (int)HttpStatusCode.BadRequest };

            await _roleRepository.DeleteAsync(role);
            return new ApiResponse { Success = true, Message = SuccessMessages.DELETED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }
    }
}
