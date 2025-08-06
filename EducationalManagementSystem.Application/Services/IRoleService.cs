using EducationalManagementSystem.Shared.DTOs.Role;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.Services
{
    public interface IRoleService
    {
        Task<ApiResponse<List<RoleDto>>> GetAllRolesAsync();
        Task<ApiResponse<RoleDto>> GetRoleByIdAsync(int id);
        Task<ApiResponse<RoleDto>> CreateRoleAsync(CreateUpdateRoleDto request);
        Task<ApiResponse<RoleDto>> UpdateRoleAsync(int id, CreateUpdateRoleDto request);
        Task<ApiResponse> DeleteRoleAsync(int id);
    }
}
