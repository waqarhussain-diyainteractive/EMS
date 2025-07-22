using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class ConfigurationConfiguration : IEntityTypeConfiguration<Configuration>
    {
        public void Configure(EntityTypeBuilder<Configuration> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Key)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Value)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(c => c.Description)
                .HasMaxLength(500);

            builder.HasIndex(c => c.Key)
                .IsUnique();

            // --- SEED DATA ---
            builder.HasData(
                new Configuration
                {
                    Id = 1,
                    Key = "OtpExpiryInMinutes",
                    Value = "10", // OTP will be valid for 10 minutes
                    Description = "The duration in minutes for which a generated OTP is valid.",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    CreatedBy = 1
                }
            );
        }
    }
}