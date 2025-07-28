using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Feedback
{
    public class CreateFeedbackDto
    {
        [Required]
        public int StudentTradeId { get; set; }

        [Required]
        [Range(1, 5)]
        public int TrainingQualityRating { get; set; }

        [Required]
        [Range(1, 5)]
        public int FacilityRating { get; set; }

        [Required]
        [Range(1, 5)]
        public int InstructorRating { get; set; }

        [Required]
        [Range(1, 5)]
        public int OverallRating { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Comments { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Suggestions { get; set; }
    }
}
