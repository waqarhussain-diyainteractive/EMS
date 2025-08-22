using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.Permission;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PermissionController : ControllerBase
    {
        private readonly IPermissionService _permissionService;
        public PermissionController(IPermissionService permissionService) { _permissionService = permissionService; }

        [HttpGet]
        [Authorize(Policy = Permissions.PermissionsManagement.Manage)]
        public async Task<IActionResult> GetAll()
            => Ok(await _permissionService.GetAllPermissionsAsync());

        [HttpGet("role/{roleId}")]
        [Authorize(Policy = Permissions.PermissionsManagement.Manage)]
        public async Task<IActionResult> GetForRole(int roleId)
            => Ok(await _permissionService.GetPermissionsForRoleAsync(roleId));

        [HttpPut("role/{roleId}")]
        [Authorize(Policy = Permissions.PermissionsManagement.Manage)]
        public async Task<IActionResult> UpdateForRole(int roleId, [FromBody] UpdateRolePermissionsDto request)
            => Ok(await _permissionService.UpdatePermissionsForRoleAsync(roleId, request));
    }
}
