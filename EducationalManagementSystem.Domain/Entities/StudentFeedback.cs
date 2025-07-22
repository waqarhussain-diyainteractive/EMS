using EducationalManagementSystem.Domain.Entities.Base;

namespace EducationalManagementSystem.Domain.Entities
{
    public class StudentFeedback : BaseEntity
    {
        public int StudentProfileId { get; set; }
        public int TradeId { get; set; }
        public int TradeBatchId { get; set; }
        public int TrainingQualityRating { get; set; }
        public int FacilityRating { get; set; }
        public int InstructorRating { get; set; }
        public int OverallRating { get; set; }
        public string Comments { get; set; } = string.Empty;
        public string? Suggestions { get; set; }
        public DateTime FeedbackDate { get; set; }

        // Navigation Properties
        public virtual StudentProfile StudentProfile { get; set; } = null!;
        public virtual Trade Trade { get; set; } = null!;
        public virtual TradeBatch TradeBatch { get; set; } = null!;
    }
}
