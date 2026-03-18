using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Infrastructure.Persistence.Configurations;

public class InformacionFinancieraConfiguration : IEntityTypeConfiguration<InformacionFinanciera>
{
    public void Configure(EntityTypeBuilder<InformacionFinanciera> builder)
    {
        builder.ToTable("InformacionFinanciera");
        builder.HasKey(x => x.IdInfoFinanciera);
        builder.Property(x => x.IdInfoFinanciera).ValueGeneratedOnAdd();

        builder.Property(x => x.IngresosMensuales).HasColumnType("decimal(18,2)");
        builder.Property(x => x.EgresosMensuales).HasColumnType("decimal(18,2)");
        builder.Property(x => x.TotalActivos).HasColumnType("decimal(18,2)");
        builder.Property(x => x.TotalPasivos).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Patrimonio).HasColumnType("decimal(18,2)");
        builder.Property(x => x.MontoOperacionesME).HasColumnType("decimal(18,2)");
        builder.Property(x => x.MontoOperacionesEfectivo).HasColumnType("decimal(18,2)");
        builder.Property(x => x.ActividadEconomica).HasMaxLength(300);
        builder.Property(x => x.FuenteIngresos).HasMaxLength(300);
        builder.Property(x => x.MonedaExtranjera).HasMaxLength(100);

        builder.HasOne(x => x.Formulario)
               .WithOne()
               .HasForeignKey<InformacionFinanciera>(x => x.IdFormulario);
    }
}
