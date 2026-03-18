using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskConsulting.Domain.Entities.Declaraciones;

namespace RiskConsulting.Infrastructure.Persistence.Configurations;

public class TipoDeclaracionConfiguration : IEntityTypeConfiguration<TipoDeclaracion>
{
    public void Configure(EntityTypeBuilder<TipoDeclaracion> builder)
    {
        builder.ToTable("TipoDeclaracion");
        builder.HasKey(x => x.IdTipoDeclaracion);
        builder.Property(x => x.IdTipoDeclaracion).ValueGeneratedOnAdd();

        builder.Property(x => x.Titulo).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Descripcion).HasMaxLength(2000).IsRequired();
        builder.Property(x => x.Orden).IsRequired();
    }
}
