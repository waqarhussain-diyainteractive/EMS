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

        // POST api/identity/token
        // This single endpoint can handle logins. The logic inside the service
        // determines if it's a password or OTP login based on the request body.
        [HttpPost("token")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            var result = await _authService.LoginAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        // POST api/identity/token/refresh
        // A dedicated sub-path for refreshing tokens.
        [HttpPost("token/refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken(RefreshTokenRequestDto request)
        {
            var result = await _authService.RefreshTokenAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        // POST api/identity/otp/login
        // A clear, grouped path for requesting login OTPs.
        [HttpPost("otp/login")]
        [AllowAnonymous]
        public async Task<IActionResult> RequestLoginOtp(RequestOtpDto request)
        {
            var result = await _authService.RequestLoginOtpAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        // POST api/identity/password-reset/request
        // A two-step flow for password resets. Step 1: Request.
        [HttpPost("password-reset/request")]
        [AllowAnonymous]
        public async Task<IActionResult> RequestPasswordReset(RequestOtpDto request)
        {
            var result = await _authService.RequestPasswordResetAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        // POST api/identity/password-reset/confirm
        // Step 2: Confirm the reset with the OTP.
        [HttpPost("password-reset/confirm")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto request)
        {
            var result = await _authService.ResetPasswordAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        // POST api/identity/activation/request
        // A two-step flow for account activation. Step 1: Request.
        [HttpPost("activation/request")]
        [AllowAnonymous]
        public async Task<IActionResult> RequestAccountVerification(RequestOtpDto request)
        {
            var result = await _authService.RequestAccountVerificationOtpAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        // POST api/identity/activation/confirm
        // Step 2: Confirm the activation with the OTP.
        [HttpPost("activation/confirm")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyAccount(VerifyAccountDto request)
        {
            var result = await _authService.VerifyAccountAsync(request);
            return StatusCode(result.StatusCode, result);
        }
    }
}
