using EducationalManagementSystem.Shared.DTOs.Permission;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.Services
{
    public interface IPermissionService
    {
        Task<ApiResponse<List<PermissionDto>>> GetAllPermissionsAsync();
        Task<ApiResponse<List<int>>> GetPermissionsForRoleAsync(int roleId);
        Task<ApiResponse> UpdatePermissionsForRoleAsync(int roleId, UpdateRolePermissionsDto request);
    }
}
