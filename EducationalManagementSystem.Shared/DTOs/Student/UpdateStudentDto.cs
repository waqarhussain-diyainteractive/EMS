using EducationalManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Student
{
    public class UpdateStudentDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        public string? CNIC { get; set; }

        public DateTime? DatofIssue { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        public string? PlaceOfBirth { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Required]
        public string Qualification { get; set; } = string.Empty;

        [Required]
        public string LastSchoolAttended { get; set; } = string.Empty;

        [Required]
        public string FatherName { get; set; } = string.Empty;

        public string? FatherCNIC { get; set; }

        public string? FatherPhoneNumber { get; set; }

        public string? FatherProfession { get; set; }

        public string? FatherWorkAddress { get; set; }

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public Session Session { get; set; }

        [Required]
        public StudentStatus Status { get; set; }
        public IFormFile? ProfilePicture { get; set; }
    }
}
