using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Infrastructure.Settings
{
    public class JwtSettings
    {
        public const string SectionName = "JwtSettings";

        [Required]
        [MinLength(32, ErrorMessage = "SecretKey must be at least 32 characters long")]
        public string SecretKey { get; set; } = string.Empty;

        [Required]
        public string Issuer { get; set; } = string.Empty;

        [Required]
        public string Audience { get; set; } = string.Empty;

        [Range(1, 1440, ErrorMessage = "AccessTokenExpiryInMinutes must be between 1 and 1440 minutes")]
        public int AccessTokenExpiryInMinutes { get; set; } = 15;

        [Range(1, 43200, ErrorMessage = "RefreshTokenExpiryInMinutes must be between 1 and 43200 minutes")]
        public int RefreshTokenExpiryInMinutes { get; set; } = 10080; // 7 days

        public bool ValidateIssuer { get; set; } = true;

        public bool ValidateAudience { get; set; } = true;

        public bool ValidateLifetime { get; set; } = true;

        public bool ValidateIssuerSigningKey { get; set; } = true;

        public TimeSpan ClockSkew { get; set; } = TimeSpan.Zero;
    }
}