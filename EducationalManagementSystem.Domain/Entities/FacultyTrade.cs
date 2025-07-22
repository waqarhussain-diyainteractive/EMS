using EducationalManagementSystem.Domain.Entities.Base;

namespace EducationalManagementSystem.Domain.Entities
{
    public class FacultyTrade : BaseEntity
    {
        public int FacultyId { get; set; }
        public int TradeId { get; set; }
        public DateTime? AssignedDate { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public virtual Faculty Faculty { get; set; } = null!;
        public virtual Trade Trade { get; set; } = null!;
    }
}
