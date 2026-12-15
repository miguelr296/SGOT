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
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles");
            builder.HasKey(role => role.Id);
            builder.Property(role => role.Name).IsRequired().HasMaxLength(30);
            builder.HasIndex(role => role.Name).IsUnique();

            builder.HasData(
                new { Id = 1, Name = "Administrador" },
                new { Id = 2, Name = "Operador" }
            );
        }
    }
}
