using EducationalManagementSystem.Shared.DTOs.User;

namespace EducationalManagementSystem.Shared.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime RefreshTokenExpiry { get; set; }
        public UserDto User { get; set; } = null!;
        public List<string> Permissions { get; set; } = new List<string>();
    }
}
