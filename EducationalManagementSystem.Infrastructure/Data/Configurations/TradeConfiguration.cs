using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class TradeConfiguration : IEntityTypeConfiguration<Trade>
    {
        public void Configure(EntityTypeBuilder<Trade> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.Description)
                .HasMaxLength(500);

            builder.HasIndex(t => t.Name)
                .IsUnique();

            // Relationships
            builder.HasMany(t => t.TradeBatches)
                .WithOne(tb => tb.Trade)
                .HasForeignKey(tb => tb.TradeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(t => t.FacultyTrades)
                .WithOne(ft => ft.Trade)
                .HasForeignKey(ft => ft.TradeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(t => t.ExaminationBoardTrades)
                .WithOne(ebt => ebt.Trade)
                .HasForeignKey(ebt => ebt.TradeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(t => t.TradeConsumables)
                .WithOne(tc => tc.Trade)
                .HasForeignKey(tc => tc.TradeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}