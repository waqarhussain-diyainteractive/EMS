using EducationalManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Faculty
{
    public class CreateFacultyDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        // Optional fields to be auto-generated if not provided
        [EmailAddress]
        public string? Email { get; set; }
        public string? Password { get; set; }

        // Faculty Profile Info
        [Required]
        public string EmployeeId { get; set; } = string.Empty;
        [Required]
        public string CNIC { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        [Required]
        public Gender Gender { get; set; }
        public string? Qualification { get; set; }
        public string? Experience { get; set; }
        public MaritalStatus MaritalStatus { get; set; }
        public string? ReferenceEmployeeId { get; set; }
        public decimal? Salary { get; set; }
        public DateTime? JoiningDate { get; set; } // Optional
        public IFormFile? ProfilePicture { get; set; }
    }
}
