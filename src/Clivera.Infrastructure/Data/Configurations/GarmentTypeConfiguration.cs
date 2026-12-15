using Clivera.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clivera.Infrastructure.Data.Configurations
{
    public class GarmentTypeConfiguration : IEntityTypeConfiguration<GarmentType>
    {
        public void Configure(EntityTypeBuilder<GarmentType> builder)
        {
            builder.ToTable("GarmentTypes");
            builder.HasKey(garmentType => garmentType.Id);
            builder.Property(garmentType => garmentType.Name).IsRequired().HasMaxLength(50);
            builder.Property(garmentType => garmentType.Description).HasMaxLength(255);
            builder.HasIndex(garmentType => garmentType.Name).IsUnique();

            builder.HasData(
            new { Id = 1, Name = "Polo" },
            new { Id = 2, Name = "Camiseta" },
            new { Id = 3, Name = "Casaca" },
            new { Id = 4, Name = "Short" },
            new { Id = 5, Name = "Estola" });
        }
    }
}
