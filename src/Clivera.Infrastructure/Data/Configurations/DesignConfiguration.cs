using Clivera.Domain.Designs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clivera.Infrastructure.Data.Configurations
{
    public class DesignConfiguration : IEntityTypeConfiguration<Design>
    {
        public void Configure(EntityTypeBuilder<Design> builder)
        {
            builder.ToTable("Designs", table =>
                table.HasCheckConstraint(
                    "CK_Designs_StitchCount_Range",
                    "[StitchCount] IS NULL OR ([StitchCount] >= 1 AND [StitchCount] <= 500000)"));
            builder.HasKey(design => design.Id);

            builder.Property(design => design.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(design => design.ImagePath)
                .HasMaxLength(500);

            builder.Property(design => design.FileName)
                .HasMaxLength(255);

            builder.Property(design => design.FileExtension)
                .HasMaxLength(10);

            builder.Property(design => design.FilePath)
                .HasMaxLength(500);
        }
    }
}
