using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class StudentTradeConfiguration : IEntityTypeConfiguration<StudentTrade>
    {
        public void Configure(EntityTypeBuilder<StudentTrade> builder)
        {
            builder.HasKey(st => st.Id);

            // FIX: Correct relationship to StudentProfile
            builder.HasOne(st => st.StudentProfile)
                .WithMany(p => p.StudentTrades)
                .HasForeignKey(st => st.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(st => new { st.StudentProfileId, st.TradeBatchId }).IsUnique();
        }
    }
}