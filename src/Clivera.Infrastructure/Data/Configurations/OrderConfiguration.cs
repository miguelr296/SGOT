using Clivera.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clivera.Infrastructure.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders", table =>
                table.HasCheckConstraint(
                    "CK_Orders_Status",
                    "[Status] IN ('Queued', 'InMachine', 'Finished', 'Delivered')"));
            builder.HasKey(order => order.Id);

            builder.Property(order => order.CommitmentDate)
                .IsRequired();

            builder.Property(order => order.MaterialsInStock)
                .IsRequired();

            builder.Property(order => order.EstimatedMinutes)
                .IsRequired();

            builder.Property(order => order.Discount)
                .HasPrecision(7, 2)
                .IsRequired();

            builder.Property(order => order.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(order => order.EstimatedAt)
                .IsRequired();

            builder.HasOne(order => order.Customer)
                .WithMany()
                .HasForeignKey(order => order.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(order => order.EstimatedBy)
                .WithMany()
                .HasForeignKey(order => order.EstimatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(order => order.Payments)
                .WithOne(payment => payment.Order)
                .HasForeignKey(payment => payment.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(order => order.Payments)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasMany(order => order.Lines)
                .WithOne(line => line.Order)
                .HasForeignKey(line => line.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(order => order.Lines)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasIndex(order => new { order.Status, order.CommitmentDate });
        }
    }
}
