using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.DTOs.User;

namespace EducationalManagementSystem.Shared.DTOs.Student
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string? GRNumber { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? CNIC { get; set; }
        public DateTime? NicIssueDate { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? PlaceOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? Qualification { get; set; }
        public string? LastSchoolAttended { get; set; }
        public string FatherName { get; set; } = string.Empty;
        public string? FatherCNIC { get; set; }
        public string? FatherPhoneNumber { get; set; }
        public string? FatherProfession { get; set; }
        public string? FatherWorkAddress { get; set; }
        public string? Address { get; set; }
        public DateTime? EnrollmentDate { get; set; }
        public bool? IsFeePaid { get; set; }
        public StudentStatus Status { get; set; }

        public List<StudentDocumentDto> Documents { get; set; } = new List<StudentDocumentDto>();
        public List<StudentTradeDto> Enrollments { get; set; } = new List<StudentTradeDto>();
        public UserDto User { get; set; } = null!;
    }
}
