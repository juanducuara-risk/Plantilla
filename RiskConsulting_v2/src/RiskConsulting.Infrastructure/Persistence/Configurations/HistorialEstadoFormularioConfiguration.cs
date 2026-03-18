using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Infrastructure.Persistence.Configurations;

public class HistorialEstadoFormularioConfiguration : IEntityTypeConfiguration<HistorialEstadoFormulario>
{
    public void Configure(EntityTypeBuilder<HistorialEstadoFormulario> builder)
    {
        builder.ToTable("HistorialEstadoFormulario");
        builder.HasKey(x => x.IdHistorial);
        builder.Property(x => x.IdHistorial).ValueGeneratedOnAdd();

        builder.Property(x => x.NombreUsuario).HasMaxLength(200);
        builder.Property(x => x.Observacion).HasMaxLength(2000);
        builder.Property(x => x.FechaCambio).IsRequired();

        builder.HasOne(x => x.Formulario)
               .WithMany()
               .HasForeignKey(x => x.IdFormulario);
    }
}
