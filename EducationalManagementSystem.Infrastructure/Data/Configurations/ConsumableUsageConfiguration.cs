using EducationalManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class ConsumableUsageConfiguration : IEntityTypeConfiguration<ConsumableUsage>
    {
        public void Configure(EntityTypeBuilder<ConsumableUsage> builder)
        {
            builder.HasKey(cu => cu.Id);

            builder.Property(cu => cu.Purpose).HasMaxLength(500);
            builder.Property(cu => cu.Remarks).HasMaxLength(500);

            // Relationships
            builder.HasOne(cu => cu.Trade)
                .WithMany()
                .HasForeignKey(cu => cu.TradeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(cu => cu.Faculty)
                .WithMany(f => f.ConsumableUsages)
                .HasForeignKey(cu => cu.FacultyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(cu => cu.TradeBatch)
                .WithMany()
                .HasForeignKey(cu => cu.TradeBatchId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}