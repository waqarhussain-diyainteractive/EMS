using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class StudentFeedbackConfiguration : IEntityTypeConfiguration<StudentFeedback>
    {
        public void Configure(EntityTypeBuilder<StudentFeedback> builder)
        {
            builder.HasKey(sf => sf.Id);

            // --- THIS IS THE FIX ---

            // 1. Define the relationship to the enrollment record (StudentTrade)
            builder.HasOne(sf => sf.StudentTrade)
                .WithMany() // An enrollment doesn't need a collection of feedback
                .HasForeignKey(sf => sf.StudentTradeId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent deleting an enrollment if it has feedback

            // 2. Define the uniqueness constraint on the enrollment ID
            // This enforces the rule: "one feedback per enrollment"
            builder.HasIndex(sf => sf.StudentTradeId).IsUnique();

            // --- END OF FIX ---
        }
    }
}