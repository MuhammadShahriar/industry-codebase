using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreHouseAI.Core.Models;

namespace StoreHouseAI.Infrastructure.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Code)
                   .IsRequired()
                   .HasMaxLength(50);
            builder.HasIndex(e => e.Code).IsUnique();

            builder.Property(e => e.Name)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(e => e.UnitOfMeasure)
                   .HasMaxLength(20);

            builder.Property(e => e.Brand)
                   .HasMaxLength(100);

            builder.Property(e => e.Category)
                   .HasMaxLength(100);

            builder.Property(e => e.CostPrice).HasColumnType("decimal(18,2)");
            builder.Property(e => e.SellingPrice).HasColumnType("decimal(18,2)");
        }
    }
}
