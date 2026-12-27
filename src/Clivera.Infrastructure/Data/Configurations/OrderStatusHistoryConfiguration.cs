using Clivera.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clivera.Infrastructure.Data.Configurations
{
    public class OrderStatusHistoryConfiguration : IEntityTypeConfiguration<OrderStatusHistory>
    {
        public void Configure(EntityTypeBuilder<OrderStatusHistory> builder)
        {
            builder.ToTable("OrderStatusHistories", table =>
                table.HasCheckConstraint(
                    "CK_OrderStatusHistories_Status",
                    "[Status] IN ('Queued', 'InMachine', 'Finished', 'Delivered')"));
            builder.HasKey(h => h.Id);

            builder.Property(h => h.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20)
                   .IsRequired();

            builder.Property(h => h.ChangedAt)
                   .IsRequired();

            builder.Property(h => h.ChangedByUserId)
                   .IsRequired();

            builder.HasOne(h => h.Order)
                   .WithMany()
                   .HasForeignKey(h => h.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(history => history.ChangedBy)
                .WithMany()
                .HasForeignKey(history => history.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
