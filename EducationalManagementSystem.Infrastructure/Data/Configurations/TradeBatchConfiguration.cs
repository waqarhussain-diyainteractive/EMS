using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class TradeBatchConfiguration : IEntityTypeConfiguration<TradeBatch>
    {
        public void Configure(EntityTypeBuilder<TradeBatch> builder)
        {
            builder.HasKey(tb => tb.Id);

            builder.Property(tb => tb.BatchNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(tb => new { tb.ExaminationBoardTradeId, tb.BatchNumber, tb.Session }).IsUnique();

            builder.Property(f => f.Status)
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.Property(f => f.Session)
                   .HasConversion<string>()
                   .HasMaxLength(50);

            // Relationships
            builder.HasOne(tb => tb.ExaminationBoardTrade)
                .WithMany()
                .HasForeignKey(tb => tb.ExaminationBoardTradeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(tb => tb.StudentTrades)
                .WithOne(st => st.TradeBatch)
                .HasForeignKey(st => st.TradeBatchId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}