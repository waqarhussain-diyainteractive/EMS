using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.HasKey(al => al.Id);

            // Corrected relationship to User (Staff)
            builder.HasOne(al => al.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(al => al.UserId)
                .OnDelete(DeleteBehavior.SetNull); // Set FK to null if user is deleted

            // Corrected relationship to StudentUser
            builder.HasOne(al => al.StudentUser)
                .WithMany() // StudentUser doesn't need a collection of logs
                .HasForeignKey(al => al.StudentUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Other properties
            builder.Property(al => al.Action).IsRequired().HasMaxLength(50);
            builder.Property(al => al.Entity).IsRequired().HasMaxLength(100);
            builder.Property(al => al.EntityId).IsRequired().HasMaxLength(50);
            builder.Property(al => al.IpAddress).IsRequired().HasMaxLength(50);
            builder.Property(al => al.UserAgent).IsRequired().HasMaxLength(500);
        }
    }
}