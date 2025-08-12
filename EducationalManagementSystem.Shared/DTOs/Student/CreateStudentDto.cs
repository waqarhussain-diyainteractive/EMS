using EducationalManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Student
{
    public class CreateStudentDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }
        public string? Password { get; set; }

        // Personal Details
        public string? CNIC { get; set; }
        public DateTime? NicIssueDate { get; set; }
        [Required]
        public DateTime? DateOfBirth { get; set; }
        public string? PlaceOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? Address { get; set; }

        // Guardian Details
        [Required]
        public string FatherName { get; set; } = string.Empty;
        [Required]
        public string FatherCNIC { get; set; } = string.Empty;
        public string? FatherPhoneNumber { get; set; }
        public string? FatherProfession { get; set; }
        public string? FatherWorkAddress { get; set; }

        // Academic Details
        [Required]
        public string Qualification { get; set; } = string.Empty;
        public string? LastSchoolAttended { get; set; }

        // Attachments
        public IFormFile? ProfilePicture { get; set; }
        public List<IFormFile>? Documents { get; set; }

        // Enrollment
        [Required]
        public List<int> TradeBatchIds { get; set; } = new List<int>();
    }
}
