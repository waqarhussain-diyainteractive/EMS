using EducationalManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class StudentProfileConfiguration : IEntityTypeConfiguration<StudentProfile>
    {
        public void Configure(EntityTypeBuilder<StudentProfile> builder)
        {
            builder.HasKey(p => p.Id);

            builder.HasOne(p => p.StudentUser)
                .WithOne(u => u.StudentProfile)
                .HasForeignKey<StudentProfile>(p => p.StudentUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(f => f.Gender)
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.Property(f => f.Status)
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
            builder.Property(p => p.GRNumber).HasMaxLength(20);
            builder.HasIndex(p => p.GRNumber).IsUnique().HasFilter("[GRNumber] IS NOT NULL");
            builder.Property(p => p.CNIC).HasMaxLength(15);
            builder.HasIndex(p => p.CNIC).IsUnique().HasFilter("[CNIC] IS NOT NULL");
            builder.Property(p => p.FatherCNIC).HasMaxLength(15);
            builder.Property(p => p.FatherPhoneNumber).HasMaxLength(20);
        }
    }
}