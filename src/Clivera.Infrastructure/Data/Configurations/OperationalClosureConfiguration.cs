using Clivera.Domain.Closures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clivera.Infrastructure.Data.Configurations
{
    public class OperationalClosureConfiguration : IEntityTypeConfiguration<OperationalClosure>
    {
        public void Configure(EntityTypeBuilder<OperationalClosure> builder)
        {
            builder.ToTable("OperationalClosures", table =>
                table.HasCheckConstraint(
                    "CK_OperationalClosures_EstimatedMinutes_Positive",
                    "[EstimatedMinutes] > 0"));
            builder.HasKey(closure => closure.Id);

            builder.Property(closure => closure.ClosedAt)
                   .IsRequired();

            builder.Property(closure => closure.EstimatedMinutes)
                   .IsRequired();

            builder.Property(closure => closure.ActualMinutes)
                   .IsRequired();

            builder.Property(closure => closure.DelayMinutes)
                   .IsRequired();

            builder.Property(closure => closure.DeviationPercentage)
                   .HasPrecision(6, 2)
                   .IsRequired();

            builder.Property(closure => closure.Notes)
                   .HasMaxLength(255);

            builder.HasOne(closure => closure.Order)
                   .WithOne()
                   .HasForeignKey<OperationalClosure>(closure => closure.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(closure => closure.OrderId)
                   .IsUnique();
        }
    }
}
