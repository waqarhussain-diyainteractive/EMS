using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.Fee;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FeeController : ControllerBase
    {
        private readonly IFeeService _feeService;

        public FeeController(IFeeService feeService)
        {
            _feeService = feeService;
        }

        [HttpPost("record-payment")]
        [Authorize(Policy = Permissions.Fees.RecordPayment)]
        public async Task<IActionResult> RecordPayment([FromBody] RecordPaymentDto request)
        {
            var result = await _feeService.RecordPaymentAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Fees.View)]
        public async Task<IActionResult> GetAllTransactions([FromQuery] FeeTransactionFilter filter)
        {
            var result = await _feeService.GetAllTransactionsAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = Permissions.Fees.Edit)]
        public async Task<IActionResult> UpdateTransaction(int id, [FromBody] UpdateFeeTransactionDto request)
        {
            var result = await _feeService.UpdateTransactionAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = Permissions.Fees.Delete)]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var result = await _feeService.DeleteTransactionAsync(id);
            return StatusCode(result.StatusCode, result);
        }
    }
}
