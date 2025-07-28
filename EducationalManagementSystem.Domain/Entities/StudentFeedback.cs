using EducationalManagementSystem.Domain.Entities.Base;

namespace EducationalManagementSystem.Domain.Entities
{
    public class StudentFeedback : BaseEntity
    {
        public int StudentTradeId { get; set; }

        public int TrainingQualityRating { get; set; }
        public int FacilityRating { get; set; }
        public int InstructorRating { get; set; }
        public int OverallRating { get; set; }
        public string Comments { get; set; } = string.Empty;
        public string? Suggestions { get; set; }
        public DateTime FeedbackDate { get; set; }

        // Navigation Property
        // This now points to the specific enrollment record.
        public virtual StudentTrade StudentTrade { get; set; } = null!;
    }
}
