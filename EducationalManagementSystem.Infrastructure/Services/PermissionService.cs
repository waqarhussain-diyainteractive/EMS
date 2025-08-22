using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.DTOs.Permission;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly ApplicationDbContext _context;
        public PermissionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<PermissionDto>>> GetAllPermissionsAsync()
        {
            var permissions = await _context.Permissions
                .AsNoTracking() // Improves performance for read-only queries
                .Select(p => new PermissionDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    GroupName = p.GroupName
                })
                .ToListAsync();

            return new ApiResponse<List<PermissionDto>> { Success = true, Data = permissions, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<List<int>>> GetPermissionsForRoleAsync(int roleId)
        {
            var permissionIds = await _context.RolePermissions
                .Where(rp => rp.RoleId == roleId)
                .Select(rp => rp.PermissionId)
                .ToListAsync();

            return new ApiResponse<List<int>> { Success = true, Data = permissionIds, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse> UpdatePermissionsForRoleAsync(int roleId, UpdateRolePermissionsDto request)
        {
            var role = await _context.Roles.FindAsync(roleId);
            if (role == null)
            {
                return new ApiResponse { Success = false, Message = "Role not found.", StatusCode = (int)HttpStatusCode.NotFound };
            }

            // Use a transaction to ensure both operations (delete and add) succeed or fail together.
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Remove all existing permissions for this role
                var existingPermissions = _context.RolePermissions.Where(rp => rp.RoleId == roleId);
                _context.RolePermissions.RemoveRange(existingPermissions);
                await _context.SaveChangesAsync(); // Commit the removal

                // Add the new permissions
                var newPermissions = request.PermissionIds.Select(pId => new RolePermission
                {
                    RoleId = roleId,
                    PermissionId = pId
                }).ToList();

                await _context.RolePermissions.AddRangeAsync(newPermissions);
                await _context.SaveChangesAsync(); // Commit the additions

                // If both operations are successful, commit the transaction
                await transaction.CommitAsync();
            }
            catch (System.Exception ex)
            {
                // If any error occurs, roll back all changes
                await transaction.RollbackAsync();
                return new ApiResponse { Success = false, Message = $"An error occurred: {ex.Message}", StatusCode = (int)HttpStatusCode.InternalServerError };
            }

            return new ApiResponse { Success = true, Message = "Permissions updated successfully.", StatusCode = (int)HttpStatusCode.OK };
        }
    }
}