using EducationalManagementSystem.Application.Utils;
using EducationalManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        private static readonly DateTime SeededAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        private static readonly string SuperAdminPasswordHash = PasswordHasher.Hash("SuperAdmin@123");

        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Name).IsRequired().HasMaxLength(100);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(100);
            builder.HasIndex(u => u.Email).IsUnique();
            builder.Property(u => u.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.HasIndex(u => u.PhoneNumber).IsUnique();
            builder.Property(u => u.PasswordHash).IsRequired();

            builder.HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(new User
            {
                Id = 1,
                RoleId = 1,
                Name = "Waqar Hussain",
                Email = "waqar.hussain.keeryo@gmail.com",
                PhoneNumber = "+923022900449",
                PasswordHash = SuperAdminPasswordHash,
                IsActive = true,
                IsEmailVerified = true,
                IsPhoneVerified = true,
                CreatedAt = SeededAt,
                CreatedBy = 1,
            });
        }
    }
}
