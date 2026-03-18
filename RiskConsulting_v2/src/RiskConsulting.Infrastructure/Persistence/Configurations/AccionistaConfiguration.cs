using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Infrastructure.Persistence.Configurations;

public class AccionistaConfiguration : IEntityTypeConfiguration<Accionista>
{
    public void Configure(EntityTypeBuilder<Accionista> builder)
    {
        builder.ToTable("Accionista");
        builder.HasKey(x => x.IdAccionista);
        builder.Property(x => x.IdAccionista).ValueGeneratedOnAdd();

        builder.Property(x => x.NombreCompleto).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Documento).HasMaxLength(20).IsRequired();
        builder.Property(x => x.PorcentajeParticipacion).HasColumnType("decimal(5,2)").IsRequired();
        builder.Property(x => x.Cargo).HasMaxLength(200);

        builder.HasOne(x => x.Formulario)
               .WithMany(x => x.Accionistas)
               .HasForeignKey(x => x.IdFormulario);
    }
}
