using Clivera.Domain.Parameters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clivera.Infrastructure.Data.Configurations
{
    public class BusinessParameterConfiguration : IEntityTypeConfiguration<BusinessParameter>
    {
        public void Configure(EntityTypeBuilder<BusinessParameter> builder)
        {
            builder.ToTable("BusinessParameters");
            builder.HasKey(parameter => parameter.Id);
            builder.Property(parameter => parameter.Key).IsRequired().HasMaxLength(40);
            builder.Property(parameter => parameter.Value).HasColumnType("decimal(7,2)");
            builder.Property(parameter => parameter.Unit).IsRequired().HasMaxLength(12);
            builder.Property(parameter => parameter.Description).IsRequired().HasMaxLength(200);
            builder.HasIndex(parameter => parameter.Key).IsUnique();

            builder.HasData(
            new { Id = 1, Key = "StitchesPerMinute", Value = (decimal?)null, Unit = "puntadas/min", Description = "Puntadas por minuto de la bordadora (R05)" },
            new { Id = 2, Key = "UnexpectedDelayBuffer", Value = (decimal?)null, Unit = "%", Description = "Buffer de imprevistos sobre el tiempo calculado (R06)" },
            new { Id = 3, Key = "MachineAlertThreshold", Value = (decimal?)120m, Unit = "min", Description = "Minutos en 'En Máquina' antes de la alerta visual (R09)" },
            new { Id = 4, Key = "SessionInactivity", Value = (decimal?)null, Unit = "min", Description = "Minutos de inactividad para cerrar la sesión (R18)" },
            new { Id = 5, Key = "RatePerThousandStitches", Value = (decimal?)null, Unit = "S/", Description = "Tarifa base por millar de puntadas (R17)" },
            new { Id = 6, Key = "MonthlyIncomeTarget", Value = (decimal?)null, Unit = "S/", Description = "Meta mensual de ingresos: alquiler y cuota del préstamo (R26)" },
            new { Id = 7, Key = "TimeContrastThreshold", Value = (decimal?)25m, Unit = "%", Description = "Umbral del aviso suave de contraste de tiempo (R27, D22)" });
        }
    }
}
