using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class TradeConsumableConfiguration : IEntityTypeConfiguration<TradeConsumable>
    {
        public void Configure(EntityTypeBuilder<TradeConsumable> builder)
        {
            builder.HasKey(tc => tc.Id);

            builder.HasIndex(tc => new { tc.TradeId, tc.ConsumableId })
                .IsUnique();
        }
    }
}