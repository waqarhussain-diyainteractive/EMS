using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Shared.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/identity")]
    [ApiController]
    public class IdentityController : ControllerBase
    {
        private readonly IAuthService _authService;

        public IdentityController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("check-user")]
        [AllowAnonymous]
        public async Task<IActionResult> CheckUserExists(RequestOtpDto request)
        {
            var result = await _authService.CheckUserExistsAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            var result = await _authService.LoginAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken(RefreshTokenRequestDto request)
        {
            var result = await _authService.RefreshTokenAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("otp/login")]
        [AllowAnonymous]
        public async Task<IActionResult> RequestLoginOtp(RequestOtpDto request)
        {
            var result = await _authService.RequestLoginOtpAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("otp/password-reset")]
        [AllowAnonymous]
        public async Task<IActionResult> RequestPasswordReset(RequestOtpDto request)
        {
            var result = await _authService.RequestPasswordResetAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("confirm/password-reset")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto request)
        {
            var result = await _authService.ResetPasswordAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("activation/request")]
        [AllowAnonymous]
        public async Task<IActionResult> RequestAccountVerification(RequestOtpDto request)
        {
            var result = await _authService.RequestAccountVerificationOtpAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("confirm/account-activation")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyAccount(VerifyAccountDto request)
        {
            var result = await _authService.VerifyAccountAsync(request);
            return StatusCode(result.StatusCode, result);
        }
    }
}
