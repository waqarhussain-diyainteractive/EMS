using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.DTOs.Permission;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly ApplicationDbContext _context;
        public PermissionService(ApplicationDbContext context) { _context = context; }

        public async Task<ApiResponse<List<PermissionDto>>> GetAllPermissionsAsync()
        {
            var permissions = await _context.Permissions
                .Select(p => new PermissionDto { /* mapping */ })
                .ToListAsync();
            return new ApiResponse<List<PermissionDto>> { Success = true, Data = permissions };
        }

        public async Task<ApiResponse<List<int>>> GetPermissionsForRoleAsync(int roleId)
        {
            var permissionIds = await _context.RolePermissions
                .Where(rp => rp.RoleId == roleId)
                .Select(rp => rp.PermissionId)
                .ToListAsync();
            return new ApiResponse<List<int>> { Success = true, Data = permissionIds };
        }

        public async Task<ApiResponse> UpdatePermissionsForRoleAsync(int roleId, UpdateRolePermissionsDto request)
        {
            // Find the role
            var role = await _context.Roles.FindAsync(roleId);
            if (role == null) return new ApiResponse { /* Not Found */ };

            // Remove all existing permissions for this role
            var existingPermissions = _context.RolePermissions.Where(rp => rp.RoleId == roleId);
            _context.RolePermissions.RemoveRange(existingPermissions);

            // Add the new permissions
            var newPermissions = request.PermissionIds.Select(pId => new RolePermission
            {
                RoleId = roleId,
                PermissionId = pId
            });
            await _context.RolePermissions.AddRangeAsync(newPermissions);

            await _context.SaveChangesAsync();
            return new ApiResponse { Success = true, Message = "Permissions updated successfully." };
        }
    }
}
