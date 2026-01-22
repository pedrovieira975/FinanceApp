using FinanceApp.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinanceApp.API.Infrastruture.Data.Configurations
{
    public class FinancialMovementsConfiguration : IEntityTypeConfiguration<FinancialMovements>
    {
        public void Configure(EntityTypeBuilder<FinancialMovements> entity)
        {
            entity.HasKey(fm => fm.Id);
            entity.Property(fm => fm.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(fm => fm.Value)
                .HasColumnName("value")
                .IsRequired();

            entity.Property(fm => fm.Date)
                .HasColumnName("date")
                .IsRequired();

            entity.Property(fm => fm.Entrance)
                .HasColumnName("entrance")
                .IsRequired();

            entity.Property(fm => fm.CompanyNif)
                .HasColumnName("companynif")
                .IsRequired();

            entity.HasOne(fm => fm.Company)
                .WithMany(c => c.FinancialMovements)
                .HasForeignKey(fm => fm.CompanyNif)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}