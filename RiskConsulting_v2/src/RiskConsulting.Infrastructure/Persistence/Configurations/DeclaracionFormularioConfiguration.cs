using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskConsulting.Domain.Entities.Declaraciones;

namespace RiskConsulting.Infrastructure.Persistence.Configurations;

public class DeclaracionFormularioConfiguration : IEntityTypeConfiguration<DeclaracionFormulario>
{
    public void Configure(EntityTypeBuilder<DeclaracionFormulario> builder)
    {
        builder.ToTable("DeclaracionFormulario");
        builder.HasKey(x => x.IdDeclaracionFormulario);
        builder.Property(x => x.IdDeclaracionFormulario).ValueGeneratedOnAdd();

        builder.HasOne(x => x.TipoDeclaracion)
               .WithMany()
               .HasForeignKey(x => x.IdTipoDeclaracion);
    }
}
