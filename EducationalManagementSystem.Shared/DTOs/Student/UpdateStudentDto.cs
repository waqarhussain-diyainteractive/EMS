using EducationalManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Student
{
    public class UpdateStudentDto
    {
        // Personal Details
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        // --- NEW: Added Email and Password for account updates ---
        [EmailAddress]
        public string? Email { get; set; }
        public string? Password { get; set; } // Password is optional; only provide if changing it.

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
        public List<IFormFile>? NewDocuments { get; set; }
        public List<int>? DocumentIdsToDelete { get; set; }

        [Required]
        public StudentStatus Status { get; set; }
    }
}
