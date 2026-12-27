using Clivera.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clivera.Infrastructure.Data.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers", table =>
                table.HasCheckConstraint("CK_Customers_Type", "[Type] IN ('Person', 'Company')"));
            builder.HasKey(customer => customer.Id);

            builder.Property(customer => customer.Type)
                .HasConversion<string>()
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(customer => customer.Name)
            .IsRequired()
            .HasMaxLength(100);

            builder.Property(customer => customer.DocumentNumber)
                .HasMaxLength(11);

            builder.Property(customer => customer.Phone)
                .IsRequired()
                .HasMaxLength(9);
        }
    }
}
