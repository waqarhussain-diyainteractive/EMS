using EducationalManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class StudentUserConfiguration : IEntityTypeConfiguration<StudentUser>
    {
        public void Configure(EntityTypeBuilder<StudentUser> builder)
        {
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(100);
            builder.HasIndex(u => u.Email).IsUnique();
            builder.Property(u => u.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.HasIndex(u => u.PhoneNumber).IsUnique();
            builder.Property(u => u.PasswordHash).IsRequired();
        }
    }
}