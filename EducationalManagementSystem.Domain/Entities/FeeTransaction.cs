using EducationalManagementSystem.Domain.Entities.Base;
using EducationalManagementSystem.Domain.Enums;

namespace EducationalManagementSystem.Domain.Entities
{
    public class FeeTransaction : BaseEntity
    {
        public int StudentProfileId { get; set; }
        public FeeType FeeType { get; set; }
        public decimal Amount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? PaymentMethod { get; set; }
        public string? TransactionReference { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public string? Remarks { get; set; }

        // Navigation Properties
        public virtual StudentProfile StudentProfile { get; set; } = null!;
    }
}
