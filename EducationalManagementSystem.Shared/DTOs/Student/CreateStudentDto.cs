using EducationalManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Student
{
    public class CreateStudentDto
    {
        // User Account Info
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }
        public string? Password { get; set; }

        // Student Profile Info
        public string? CNIC { get; set; }
        public DateTime? DatofIssue { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }
        public string? PlaceOfBirth { get; set; }
        
        [Required]
        public Gender Gender { get; set; }

        [Required]
        public string Qualification { get; set; } = string.Empty;
        public string? LastSchoolAttended { get; set; }

        [Required]
        public string FatherName { get; set; } = string.Empty;

        [Required]
        public string? FatherCNIC { get; set; }
        public string? FatherPhoneNumber { get; set; }
        public string? FatherProfession { get; set; }
        public string? FatherWorkAddress { get; set; }
        public string? Address { get; set; }

        [Required]
        public Session Session { get; set; }
        public IFormFile? ProfilePicture { get; set; }
    }
}
