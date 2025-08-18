using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.DTOs.Fee;
using EducationalManagementSystem.Shared.Models;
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

        [HttpGet]
        public async Task<IActionResult> GetAllTransactions([FromQuery] FeeTransactionFilter filter)
        {
            var result = await _feeService.GetAllTransactionsAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTransaction(int id, [FromBody] UpdateFeeTransactionDto request)
        {
            var result = await _feeService.UpdateTransactionAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var result = await _feeService.DeleteTransactionAsync(id);
            return StatusCode(result.StatusCode, result);
        }
    }
}
