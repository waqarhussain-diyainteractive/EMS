using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.User
{
    public class UpdateUserDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MinLength(6)]
        public string? Password { get; set; }

        [Required]
        public bool IsActive { get; set; }
        public bool IsEmailVerified { get; set; } = false;
        public bool IsPhoneVerified { get; set; } = false;
        public IFormFile? ProfilePicture { get; set; }

        [Required]
        public int RoleId { get; set; }
    }
}
