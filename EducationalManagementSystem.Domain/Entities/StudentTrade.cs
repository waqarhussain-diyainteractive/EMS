using EducationalManagementSystem.Domain.Entities.Base;

namespace EducationalManagementSystem.Domain.Entities
{
    public class StudentTrade : BaseEntity
    {
        public int StudentProfileId { get; set; }
        public int TradeBatchId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual StudentProfile StudentProfile { get; set; } = null!;
        public virtual TradeBatch TradeBatch { get; set; } = null!;
    }
}
