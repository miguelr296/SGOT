using Clivera.Domain.Payments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clivera.Infrastructure.Data.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments", table =>
                table.HasCheckConstraint("CK_Payments_Method", "[Method] IN ('Cash', 'DigitalTransfer')"));
            builder.HasKey(payment => payment.Id);

            builder.Property(payment => payment.Amount)
                .HasPrecision(7, 2)
                .IsRequired();

            builder.Property(payment => payment.Method)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(payment => payment.PaidAt)
                .IsRequired();
        }
    }
}
