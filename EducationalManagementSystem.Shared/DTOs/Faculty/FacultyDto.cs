using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.DTOs.User;

namespace EducationalManagementSystem.Shared.DTOs.Faculty
{
    public class FacultyDto
    {
        public int Id { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public string CNIC { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? Qualification { get; set; }
        public string? Experience { get; set; }
        public MaritalStatus MaritalStatus { get; set; }
        public string? ReferenceEmployeeId { get; set; }
        public DateTime? JoiningDate { get; set; }
        public decimal? Salary { get; set; }
        public FacultyStatus Status { get; set; }

        public UserDto User { get; set; } = null!;
        public List<string> AssignedTrades { get; set; } = new List<string>();
        public List<FacultyAssignmentDto> Assignments { get; set; } = new List<FacultyAssignmentDto>();
    }
}
