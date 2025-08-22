using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Application.Utils;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Infrastructure.Settings;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.Auth;
using EducationalManagementSystem.Shared.DTOs.User;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IStudentUserRepository _studentUserRepository;
        private readonly IStudentProfileRepository _studentProfileRepository;
        private readonly IJwtService _jwtService;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly ApplicationDbContext _context;
        private readonly JwtSettings _jwtSettings;

        public AuthService(
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            IStudentUserRepository studentUserRepository,
            IStudentProfileRepository studentProfileRepository,
            IJwtService jwtService,
            IOptions<JwtSettings> jwtSettings,
            IEmailService emailService,
            ISmsService smsService,
            ApplicationDbContext context)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _studentUserRepository = studentUserRepository;
            _studentProfileRepository = studentProfileRepository;
            _jwtService = jwtService;
            _jwtSettings = jwtSettings.Value;
            _emailService = emailService;
            _smsService = smsService;
            _context = context;
        }

        public async Task<ApiResponse> CheckUserExistsAsync(RequestOtpDto request)
        {
            bool isEmail = IsValidEmail(request.EmailOrPhone);

            // Check both user tables, including soft-deleted ones for a comprehensive check
            var user = isEmail
                ? await _userRepository.GetUserByEmailAsync(request.EmailOrPhone)
                : await _userRepository.GetUserByPhoneAsync(request.EmailOrPhone);

            if (user == null)
            {
                var studentUser = isEmail
                    ? await _studentUserRepository.GetUserByEmailAsync(request.EmailOrPhone)
                    : await _studentUserRepository.GetUserByPhoneAsync(request.EmailOrPhone);

                if (studentUser == null)
                {
                    return new ApiResponse { Success = false, Message = "No account found with this email or phone number.", StatusCode = (int)HttpStatusCode.NotFound };
                }
            }

            // If a user (staff or student) was found, return success.
            // We don't give away any more information than necessary.
            return new ApiResponse { Success = true, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginRequestDto request)
        {
            bool isEmail = IsValidEmail(request.EmailOrPhone);

            var user = isEmail
                ? await _userRepository.GetUserByEmailAsync(request.EmailOrPhone)
                : await _userRepository.GetUserByPhoneAsync(request.EmailOrPhone);
            if (user != null) return await AuthenticateUserAsync(user, request);

            var studentUser = isEmail
                ? await _studentUserRepository.GetUserByEmailAsync(request.EmailOrPhone)
                : await _studentUserRepository.GetUserByPhoneAsync(request.EmailOrPhone);
            if (studentUser != null) return await AuthenticateStudentUserAsync(studentUser, request);

            return new ApiResponse<AuthResponseDto> { Success = false, Message = ErrorMessages.INVALID_CREDENTIALS, StatusCode = (int)HttpStatusCode.Unauthorized };
        }

        public async Task<ApiResponse<AuthResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var principal = _jwtService.GetPrincipalFromExpiredToken(request.AccessToken);
            if (principal?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value is not string userIdStr ||
                principal.Claims.FirstOrDefault(c => c.Type == "userType")?.Value is not string userType)
            {
                return new ApiResponse<AuthResponseDto> { Success = false, Message = ErrorMessages.INVALID_TOKEN, StatusCode = (int)HttpStatusCode.BadRequest };
            }

            if (!int.TryParse(userIdStr, out var userId))
            {
                return new ApiResponse<AuthResponseDto> { Success = false, Message = ErrorMessages.INVALID_TOKEN, StatusCode = (int)HttpStatusCode.BadRequest };
            }

            if (userType == "Staff")
            {
                var user = await _userRepository.GetUserByIdWithRoleAsync(userId);
                if (user == null || !user.IsActive || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiry <= DateTime.UtcNow)
                    return new ApiResponse<AuthResponseDto> { Success = false, Message = ErrorMessages.INVALID_TOKEN, StatusCode = (int)HttpStatusCode.BadRequest };

                return await GenerateUserTokensAndResponse(user);
            }
            else if (userType == "Student")
            {
                var studentUser = await _studentUserRepository.GetByIdAsync(userId);
                if (studentUser == null || !studentUser.IsActive || studentUser.RefreshToken != request.RefreshToken || studentUser.RefreshTokenExpiry <= DateTime.UtcNow)
                    return new ApiResponse<AuthResponseDto> { Success = false, Message = ErrorMessages.INVALID_TOKEN, StatusCode = (int)HttpStatusCode.BadRequest };
                return await GenerateStudentTokensAndResponse(studentUser);
            }

            return new ApiResponse<AuthResponseDto> { Success = false, Message = ErrorMessages.INVALID_TOKEN, StatusCode = (int)HttpStatusCode.BadRequest };
        }

        public async Task<ApiResponse> RequestLoginOtpAsync(RequestOtpDto request) => await HandleOtpRequest(request, OtpType.Login);
        public async Task<ApiResponse> RequestPasswordResetAsync(RequestOtpDto request) => await HandleOtpRequest(request, OtpType.PasswordReset);
        public async Task<ApiResponse> RequestAccountVerificationOtpAsync(RequestOtpDto request) => await HandleOtpRequest(request, OtpType.AccountVerification, true); // Only for staff
        public async Task<ApiResponse> RequestPhoneNumberVerificationAsync(RequestOtpDto request) => await HandleOtpRequest(request, OtpType.PhoneVerification);

        public async Task<ApiResponse> ResetPasswordAsync(ResetPasswordDto request)
        {
            bool isEmail = IsValidEmail(request.EmailOrPhone);
            dynamic user;
            if (isEmail) user = (object)await _userRepository.GetUserByEmailEvenIfDeletedAsync(request.EmailOrPhone) ?? await _studentUserRepository.GetUserByEmailEvenIfDeletedAsync(request.EmailOrPhone);
            else user = (object)await _userRepository.GetUserByPhoneEvenIfDeletedAsync(request.EmailOrPhone) ?? await _studentUserRepository.GetUserByPhoneEvenIfDeletedAsync(request.EmailOrPhone);

            if (user == null) return new ApiResponse { Success = false, Message = ErrorMessages.USER_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            if (user.IsDeleted) return new ApiResponse { Success = false, Message = "This account has been deleted.", StatusCode = (int)HttpStatusCode.Forbidden };
            if (!user.IsActive) return new ApiResponse { Success = false, Message = "Account is deactivated.", StatusCode = (int)HttpStatusCode.Forbidden };

            if (user.OtpCode != request.Otp || user.OtpExpiry <= DateTime.UtcNow || user.OtpType != OtpType.PasswordReset)
                return new ApiResponse { Success = false, Message = ErrorMessages.INVALID_OTP, StatusCode = (int)HttpStatusCode.BadRequest };

            user.PasswordHash = PasswordHasher.Hash(request.NewPassword);
            user.OtpCode = null; user.OtpExpiry = null; user.OtpType = null;

            if (user is User) await _userRepository.UpdateAsync(user);
            else if (user is StudentUser) await _studentUserRepository.UpdateAsync(user);

            return new ApiResponse { Success = true, Message = SuccessMessages.PASSWORD_RESET_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse> VerifyAccountAsync(VerifyAccountDto request)
        {
            bool isEmail = IsValidEmail(request.EmailOrPhone);
            var user = isEmail
                ? await _userRepository.GetUserByEmailEvenIfDeletedAsync(request.EmailOrPhone)
                : await _userRepository.GetUserByPhoneEvenIfDeletedAsync(request.EmailOrPhone);

            if (user == null) return new ApiResponse { Success = false, Message = ErrorMessages.USER_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            if (user.IsDeleted) return new ApiResponse { Success = false, Message = "This account has been deleted.", StatusCode = (int)HttpStatusCode.Forbidden };

            if (user.OtpCode != request.Otp || user.OtpExpiry <= DateTime.UtcNow || user.OtpType != OtpType.AccountVerification)
                return new ApiResponse { Success = false, Message = ErrorMessages.INVALID_OTP, StatusCode = (int)HttpStatusCode.BadRequest };

            user.IsActive = true;
            user.IsPhoneVerified = !isEmail;
            user.IsEmailVerified = isEmail;
            user.OtpCode = null; user.OtpExpiry = null; user.OtpType = null;
            await _userRepository.UpdateAsync(user);

            return new ApiResponse { Success = true, Message = "Account activated successfully.", StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse> VerifyPhoneNumberAsync(VerifyPhoneNumberDto request)
        {
            var user = await _userRepository.GetUserByPhoneEvenIfDeletedAsync(request.PhoneNumber);
            if (user != null)
            {
                if (user.IsDeleted) return new ApiResponse { Success = false, Message = "This account has been deleted.", StatusCode = (int)HttpStatusCode.Forbidden };
                return await VerifyOtp(user, request.Otp, OtpType.PhoneVerification);
            }

            var studentUser = await _studentUserRepository.GetUserByPhoneEvenIfDeletedAsync(request.PhoneNumber);
            if (studentUser != null)
            {
                if (studentUser.IsDeleted) return new ApiResponse { Success = false, Message = "This account has been deleted.", StatusCode = (int)HttpStatusCode.Forbidden };
                return await VerifyOtp(studentUser, request.Otp, OtpType.PhoneVerification);
            }

            return new ApiResponse { Success = false, Message = ErrorMessages.USER_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
        }

        #region Private Helper Methods
        private async Task<ApiResponse> HandleOtpRequest(RequestOtpDto request, OtpType otpType, bool staffOnly = false)
        {
            bool isEmail = IsValidEmail(request.EmailOrPhone);
            dynamic user;
            if (isEmail) user = (object)await _userRepository.GetUserByEmailEvenIfDeletedAsync(request.EmailOrPhone) ?? await _studentUserRepository.GetUserByEmailEvenIfDeletedAsync(request.EmailOrPhone);
            else user = (object)await _userRepository.GetUserByPhoneEvenIfDeletedAsync(request.EmailOrPhone) ?? await _studentUserRepository.GetUserByPhoneEvenIfDeletedAsync(request.EmailOrPhone);

            if (user == null) return new ApiResponse { Success = true, Message = SuccessMessages.OTP_SENT_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
            if (user.IsDeleted) return new ApiResponse { Success = false, Message = "This account has been deleted.", StatusCode = (int)HttpStatusCode.Forbidden };
            if (staffOnly && user is StudentUser) return new ApiResponse { Success = true, Message = SuccessMessages.OTP_SENT_SUCCESS, StatusCode = (int)HttpStatusCode.OK };

            if (!user.IsActive && otpType is OtpType.Login or OtpType.PasswordReset) return new ApiResponse { Success = false, Message = "Account is deactivated.", StatusCode = (int)HttpStatusCode.Forbidden };
            if (user.IsPhoneVerified && otpType == OtpType.PhoneVerification && !isEmail) return new ApiResponse { Success = false, Message = "Phone number is already verified.", StatusCode = (int)HttpStatusCode.BadRequest };
            if (user.IsEmailVerified && otpType == OtpType.PhoneVerification && isEmail) return new ApiResponse { Success = false, Message = "Email is already verified.", StatusCode = (int)HttpStatusCode.BadRequest };
            if (user.IsActive && otpType == OtpType.AccountVerification) return new ApiResponse { Success = false, Message = "Account is already active.", StatusCode = (int)HttpStatusCode.BadRequest };

            return await SendOtpAsync(user, otpType, isEmail);
        }

        private async Task<ApiResponse> SendOtpAsync(dynamic user, OtpType otpType, bool isEmail)
        {
            var otpExpiryConfig = await _context.Configurations.FirstOrDefaultAsync(c => c.Key == "OtpExpiryInMinutes");
            var expiryMinutes = otpExpiryConfig != null ? int.Parse(otpExpiryConfig.Value) : 10;
            var otp = GenerateSecureOtp();

            user.OtpCode = otp;
            user.OtpExpiry = DateTime.UtcNow.AddMinutes(expiryMinutes);
            user.OtpType = otpType;

            if (user is User) await _userRepository.UpdateAsync(user);
            else if (user is StudentUser) await _studentUserRepository.UpdateAsync(user);

            string messageBody = $"Your EMS code is: <strong>{otp}</strong>. It is valid for {expiryMinutes} minutes.";
            if (isEmail) await _emailService.SendEmailAsync(user.Email, "EMS - Verification Code", messageBody);
            else await _smsService.SendSmsAsync(user.PhoneNumber, $"Your EMS code is: {otp}");

            return new ApiResponse { Success = true, Message = SuccessMessages.OTP_SENT_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        private async Task<ApiResponse> VerifyOtp(dynamic user, string otp, OtpType expectedType)
        {
            if (user == null || user.OtpCode != otp || user.OtpExpiry <= DateTime.UtcNow || user.OtpType != expectedType)
                return new ApiResponse { Success = false, Message = ErrorMessages.INVALID_OTP, StatusCode = (int)HttpStatusCode.BadRequest };

            if (user is User) user.IsPhoneVerified = true;
            else if (user is StudentUser) user.IsPhoneVerified = true;

            user.OtpCode = null; user.OtpExpiry = null; user.OtpType = null;

            if (user is User) await _userRepository.UpdateAsync(user);
            else if (user is StudentUser) await _studentUserRepository.UpdateAsync(user);

            return new ApiResponse { Success = true, Message = SuccessMessages.PHONE_VERIFIED, StatusCode = (int)HttpStatusCode.OK };
        }

        private async Task<ApiResponse<AuthResponseDto>> AuthenticateUserAsync(User user, LoginRequestDto request)
        {
            if (!user.IsActive) return new ApiResponse<AuthResponseDto> { Success = false, Message = "Your account is inactive. Please verify your account via OTP.", StatusCode = (int)HttpStatusCode.Forbidden };

            bool isAuthenticated = (!string.IsNullOrEmpty(request.Password) && PasswordHasher.Verify(request.Password, user.PasswordHash!)) ||
                                   (!string.IsNullOrEmpty(request.Otp) && user.OtpCode == request.Otp && user.OtpExpiry > DateTime.UtcNow && user.OtpType == OtpType.Login);

            if (!isAuthenticated)
            {
                if (!string.IsNullOrEmpty(request.Otp)) return new ApiResponse<AuthResponseDto> { Success = false, Message = ErrorMessages.INVALID_OTP, StatusCode = (int)HttpStatusCode.BadRequest };
                return new ApiResponse<AuthResponseDto> { Success = false, Message = ErrorMessages.INVALID_CREDENTIALS, StatusCode = (int)HttpStatusCode.Unauthorized };
            }

            return await GenerateUserTokensAndResponse(user);
        }

        private async Task<ApiResponse<AuthResponseDto>> AuthenticateStudentUserAsync(StudentUser user, LoginRequestDto request)
        {
            if (!user.IsActive) return new ApiResponse<AuthResponseDto> { Success = false, Message = "Your account is inactive. Please pay the admission fee.", StatusCode = (int)HttpStatusCode.Forbidden };

            bool isAuthenticated = (!string.IsNullOrEmpty(request.Password) && PasswordHasher.Verify(request.Password, user.PasswordHash!)) ||
                                   (!string.IsNullOrEmpty(request.Otp) && user.OtpCode == request.Otp && user.OtpExpiry > DateTime.UtcNow && user.OtpType == OtpType.Login);

            if (!isAuthenticated)
            {
                if (!string.IsNullOrEmpty(request.Otp)) return new ApiResponse<AuthResponseDto> { Success = false, Message = ErrorMessages.INVALID_OTP, StatusCode = (int)HttpStatusCode.BadRequest };
                return new ApiResponse<AuthResponseDto> { Success = false, Message = ErrorMessages.INVALID_CREDENTIALS, StatusCode = (int)HttpStatusCode.Unauthorized };
            }

            return await GenerateStudentTokensAndResponse(user);
        }

        private async Task<ApiResponse<AuthResponseDto>> GenerateUserTokensAndResponse(User user)
        {
            user.LastLoginAt = DateTime.UtcNow;
            user.RefreshToken = _jwtService.GenerateRefreshToken();
            user.RefreshTokenExpiry = DateTime.UtcNow.AddMinutes(_jwtSettings.RefreshTokenExpiryInMinutes);
            await _userRepository.UpdateAsync(user);

            var userWithDetails = await _userRepository.GetUserByIdWithRoleAsync(user.Id);
            var accessToken = _jwtService.GenerateAccessTokenForStaff(user);

            // 1. Get all roles assigned to this user
            var userRoleIds = await _context.Users
                .Where(ur => ur.RoleId == user.Id)
                .Select(ur => ur.RoleId)
                .ToListAsync();

            // 2. Get all permissions associated with those roles (distinct to avoid duplicates)
            var permissions = await _context.RolePermissions
                .Where(rp => rp.RoleId == user.RoleId)
                .Select(rp => rp.Permission.Name)
                .Distinct()
                .ToListAsync();

            var response = new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = user.RefreshToken,
                RefreshTokenExpiry = user.RefreshTokenExpiry.Value,
                User = new UserDto
                {
                    Id = userWithDetails.Id,
                    Name = userWithDetails.Name,
                    Email = userWithDetails.Email,
                    Role = userWithDetails.Role.Name,
                    IsActive = userWithDetails.IsActive,
                    LastLoginAt = userWithDetails.LastLoginAt,
                    ProfilePicture = userWithDetails.ProfilePicture
                },
                // 3. Add the permissions to the response
                Permissions = permissions
            };
            return new ApiResponse<AuthResponseDto> { Success = true, Data = response, Message = SuccessMessages.LOGIN_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        private async Task<ApiResponse<AuthResponseDto>> GenerateStudentTokensAndResponse(StudentUser user)
        {
            user.LastLoginAt = DateTime.UtcNow;
            user.RefreshToken = _jwtService.GenerateRefreshToken();
            user.RefreshTokenExpiry = DateTime.UtcNow.AddMinutes(_jwtSettings.RefreshTokenExpiryInMinutes);
            await _studentUserRepository.UpdateAsync(user);

            var studentProfile = (await _studentProfileRepository.FindAsync(p => p.StudentUserId == user.Id)).FirstOrDefault();
            var studentName = studentProfile?.Name ?? "Student";

            var accessToken = _jwtService.GenerateAccessTokenForStudent(user, studentName);
            var response = new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = user.RefreshToken,
                RefreshTokenExpiry = user.RefreshTokenExpiry.Value,
                User = new UserDto { Id = user.Id, Name = studentName, Email = user.Email, Role = "Student", IsActive = user.IsActive, LastLoginAt = user.LastLoginAt, ProfilePicture = user.ProfilePicture }
            };
            return new ApiResponse<AuthResponseDto> { Success = true, Data = response, Message = SuccessMessages.LOGIN_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        private bool IsValidEmail(string email)
        {
            try { var addr = new MailAddress(email); return addr.Address == email; }
            catch { return false; }
        }

        private static string GenerateSecureOtp()
        {
            const string chars = "ABCDEFGHJKLMNOPQRSTUVWXYZ0123456789"; // Removed I, O for readability
            var result = new StringBuilder(6);
            for (int i = 0; i < 6; i++)
            {
                var index = RandomNumberGenerator.GetInt32(chars.Length);
                result.Append(chars[index]);
            }
            return result.ToString();
        }

        #endregion
    }
}