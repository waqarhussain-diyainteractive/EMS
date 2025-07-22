using EducationalManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        private static readonly DateTime SeededAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Name).IsRequired().HasMaxLength(50);
            builder.HasIndex(r => r.Name).IsUnique();

            builder.HasData(
                new Role { Id = 1, Name = "SuperAdmin", Description = "Full system access.", CreatedAt = SeededAt, CreatedBy = 1 },
                new Role { Id = 2, Name = "Admin", Description = "Administrative access.", CreatedAt = SeededAt, CreatedBy = 1 },
                new Role { Id = 3, Name = "Faculty", Description = "Faculty member access.", CreatedAt = SeededAt, CreatedBy = 1 },
                new Role { Id = 4, Name = "HR", Description = "Human Resources access.", CreatedAt = SeededAt, CreatedBy = 1 }
            );
        }
    }
}