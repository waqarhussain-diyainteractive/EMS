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

        // Optional: Only provide a value if you want to change the password
        [MinLength(6)]
        public string? Password { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        public bool IsEmailVerified { get; set; }

        [Required]
        public bool IsPhoneVerified { get; set; }

        // Optional: Only provide a file if you want to change the picture
        public IFormFile? ProfilePicture { get; set; }

        [Required]
        public int RoleId { get; set; }
    }
}
