using FinanceApp.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinanceApp.API.Infrastruture.Data.Configurations
{
    public class CompaniesConfiguration : IEntityTypeConfiguration<Companies>
    {
        public void Configure(EntityTypeBuilder<Companies> entity)
        {
            entity.Property(c => c.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();
            entity.HasIndex(c => c.Id)
                .IsUnique();

            entity.Property(c => c.Name)
                .HasColumnName("name")
                .IsRequired()
                .HasMaxLength(255);

            entity.HasKey(c => c.Nif);
            entity.Property(c => c.Nif)
                .HasColumnName("nif")
                .IsRequired();
        }
    }
}