using Clivera.Domain.Receivables;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clivera.Infrastructure.Data.Configurations
{
    public class ReceivableConfiguration : IEntityTypeConfiguration<Receivable>
    {
        public void Configure(EntityTypeBuilder<Receivable> builder)
        {
            builder.ToTable("Receivables", table =>
                table.HasCheckConstraint("CK_Receivables_Status", "[Status] IN ('Pending', 'Partial', 'Settled')"));
            builder.HasKey(receivable => receivable.Id);

            builder.Property(receivable => receivable.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20)
                   .IsRequired();

            builder.HasOne(receivable => receivable.Order)
                   .WithOne()
                   .HasForeignKey<Receivable>(receivable => receivable.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(receivable => receivable.OrderId)
                   .IsUnique();
        }
    }
}
