using EducationalManagementSystem.Domain.Entities.Base;
using EducationalManagementSystem.Domain.Enums;

namespace EducationalManagementSystem.Domain.Entities
{
    public class Faculty : BaseEntity
    {
        public int UserId { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public string CNIC { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? Qualification { get; set; }
        public string? Experience { get; set; }
        public MaritalStatus MaritalStatus { get; set; } = MaritalStatus.Unmarried;
        public string? ReferenceEmployeeId { get; set; }
        public DateTime? JoiningDate { get; set; }
        public decimal? Salary { get; set; }
        public FacultyStatus Status { get; set; } = FacultyStatus.Active;

        public virtual User User { get; set; } = null!;
        public virtual ICollection<FacultyTrade> FacultyTrades { get; set; } = new List<FacultyTrade>();
        public virtual ICollection<ConsumableUsage> ConsumableUsages { get; set; } = new List<ConsumableUsage>();
        public virtual ICollection<FacultyAssignment> FacultyAssignments { get; set; } = new List<FacultyAssignment>();
    }
}
