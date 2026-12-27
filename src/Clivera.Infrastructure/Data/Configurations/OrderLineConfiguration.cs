using Clivera.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clivera.Infrastructure.Data.Configurations
{
    public class OrderLineConfiguration : IEntityTypeConfiguration<OrderLine>
    {
        public void Configure(EntityTypeBuilder<OrderLine> builder)
        {
            builder.ToTable("OrderLines");
            builder.HasKey(line => line.Id);

            builder.Property(line => line.Quantity)
                .IsRequired();

            builder.Property(line => line.UnitPrice)
                .HasPrecision(7, 2)
                .IsRequired();

            builder.Property(line => line.EmbroideryDescription)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(line => line.WidthCm)
                .HasPrecision(5, 2)
                .IsRequired();

            builder.Property(line => line.HeightCm)
                .HasPrecision(5, 2)
                .IsRequired();

            builder.Property(line => line.TechnicalNotes)
                .HasMaxLength(500);

            builder.HasOne(line => line.GarmentType)
                .WithMany()
                .HasForeignKey(line => line.GarmentTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(line => line.Design)
                .WithMany()
                .HasForeignKey(line => line.DesignId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
