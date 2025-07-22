using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Shared.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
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

        [HttpPost("request-login-otp")]
        [AllowAnonymous]
        public async Task<IActionResult> RequestLoginOtp(RequestOtpDto request)
        {
            var result = await _authService.RequestLoginOtpAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("request-password-reset")]
        [AllowAnonymous]
        public async Task<IActionResult> RequestPasswordReset(RequestOtpDto request)
        {
            var result = await _authService.RequestPasswordResetAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto request)
        {
            var result = await _authService.ResetPasswordAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("request-account-verification")]
        [AllowAnonymous]
        public async Task<IActionResult> RequestAccountVerification(RequestOtpDto request)
        {
            var result = await _authService.RequestAccountVerificationOtpAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("verify-account")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyAccount(VerifyAccountDto request)
        {
            var result = await _authService.VerifyAccountAsync(request);
            return StatusCode(result.StatusCode, result);
        }
    }
}
