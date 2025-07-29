using EducationalManagementSystem.Shared.DTOs.Auth;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.Services
{
    public interface IAuthService
    {
        Task<ApiResponse> CheckUserExistsAsync(RequestOtpDto request);
        Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginRequestDto request);
        Task<ApiResponse<AuthResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request);
        Task<ApiResponse> RequestPasswordResetAsync(RequestOtpDto request);
        Task<ApiResponse> ResetPasswordAsync(ResetPasswordDto request);
        Task<ApiResponse> RequestLoginOtpAsync(RequestOtpDto request);
        Task<ApiResponse> RequestAccountVerificationOtpAsync(RequestOtpDto request);
        Task<ApiResponse> VerifyAccountAsync(VerifyAccountDto request);
    }
}
