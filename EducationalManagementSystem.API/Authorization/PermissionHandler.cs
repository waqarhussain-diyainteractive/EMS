using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EducationalManagementSystem.API.Authorization
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string Permission { get; }
        public PermissionRequirement(string permission) => Permission = permission;
    }

    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly ApplicationDbContext _context;
        public PermissionHandler(ApplicationDbContext context) => _context = context;

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            var userIdClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return; // User not found
            }

            // Get the user and their RoleId directly
            var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return;

            // SuperAdmins (assuming RoleId = 1) can do anything
            if (user.RoleId == 1) // SuperAdmin Role ID
            {
                context.Succeed(requirement);
                return;
            }

            // Check the database for the specific permission for the user's role
            var hasPermission = await _context.RolePermissions
                .AnyAsync(rp => rp.RoleId == user.RoleId && rp.Permission.Name == requirement.Permission);

            if (hasPermission)
            {
                context.Succeed(requirement);
            }
        }
    }
}
