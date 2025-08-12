using EducationalManagementSystem.Domain.Entities.Base;
using EducationalManagementSystem.Domain.Enums;

namespace EducationalManagementSystem.Domain.Entities
{
    public class StudentProfile : BaseEntity
    {
        public int StudentUserId { get; set; }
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
        public bool? IsFeePaid { get; set; } = false;
        public StudentStatus Status { get; set; } = StudentStatus.Pending;

        public virtual StudentUser StudentUser { get; set; } = null!;
        public virtual ICollection<StudentTrade> StudentTrades { get; set; } = new List<StudentTrade>();
        public virtual ICollection<FeeTransaction> FeeTransactions { get; set; } = new List<FeeTransaction>();
        public virtual ICollection<StudentFeedback> StudentFeedbacks { get; set; } = new List<StudentFeedback>();
        public virtual ICollection<StudentDocument> Documents { get; set; } = new List<StudentDocument>();
    }
}
