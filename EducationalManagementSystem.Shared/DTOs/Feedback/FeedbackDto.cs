using EducationalManagementSystem.Domain.Enums;

namespace EducationalManagementSystem.Shared.DTOs.Feedback
{
    public class FeedbackDto
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string TradeName { get; set; } = string.Empty;
        public string BoardName { get; set; } = string.Empty;
        public string BatchNumber { get; set; } = string.Empty;
        public Session Session { get; set; }
        public DateTime FeedbackDate { get; set; }
        public int TrainingQualityRating { get; set; }
        public int FacilityRating { get; set; }
        public int InstructorRating { get; set; }
        public int OverallRating { get; set; }
        public string Comments { get; set; } = string.Empty;
        public string? Suggestions { get; set; }
    }
}
