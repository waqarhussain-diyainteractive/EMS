using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.DTOs.Fee;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.HR)}")]
    public class FeeController : ControllerBase
    {
        private readonly IFeeService _feeService;

        public FeeController(IFeeService feeService)
        {
            _feeService = feeService;
        }

        [HttpPost("record-payment")]
        public async Task<IActionResult> RecordPayment([FromBody] RecordPaymentDto request)
        {
            var result = await _feeService.RecordPaymentAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        // Other fee-related endpoints like GetFeeHistory can be added here later.
    }
}
