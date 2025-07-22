using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class ExaminationBoardTradeConfiguration : IEntityTypeConfiguration<ExaminationBoardTrade>
    {
        public void Configure(EntityTypeBuilder<ExaminationBoardTrade> builder)
        {
            builder.HasKey(ebt => ebt.Id);

            builder.Property(ebt => ebt.Fee)
                .HasPrecision(18, 2);

            builder.HasIndex(ebt => new { ebt.ExaminationBoardId, ebt.TradeId })
                .IsUnique();
        }
    }
}