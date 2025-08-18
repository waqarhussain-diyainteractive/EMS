using EducationalManagementSystem.Domain.Entities.Base;

namespace EducationalManagementSystem.Domain.Entities
{
    public class FacultyAssignment : BaseEntity
    {
        public int FacultyId { get; set; }
        public int TradeBatchId { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public virtual Faculty Faculty { get; set; } = null!;
        public virtual TradeBatch TradeBatch { get; set; } = null!;
    }
}
