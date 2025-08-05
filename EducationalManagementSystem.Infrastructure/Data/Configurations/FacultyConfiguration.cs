using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class FacultyConfiguration : IEntityTypeConfiguration<Faculty>
    {
        public void Configure(EntityTypeBuilder<Faculty> builder)
        {
            builder.HasKey(f => f.Id);

            builder.HasOne(f => f.User)
                .WithOne(u => u.FacultyProfile)
                .HasForeignKey<Faculty>(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(f => f.EmployeeId).IsRequired().HasMaxLength(20);
            builder.HasIndex(f => f.EmployeeId).IsUnique();
            builder.Property(f => f.CNIC).IsRequired().HasMaxLength(15);
            builder.HasIndex(f => f.CNIC).IsUnique();
            builder.Property(f => f.Salary).HasPrecision(18, 2);

            builder.Property(f => f.Gender)
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.Property(f => f.Status)
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.Property(f => f.MaritalStatus)
                   .HasConversion<string>()
                   .HasMaxLength(50);
        }
    }
}