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

            // FIX: Correct relationship to StudentProfile
            builder.HasOne(sf => sf.StudentProfile)
                .WithMany(p => p.StudentFeedbacks)
                .HasForeignKey(sf => sf.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(sf => new { sf.StudentProfileId, sf.TradeId, sf.TradeBatchId }).IsUnique();
        }
    }
}